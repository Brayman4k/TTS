using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TTS
{
    internal sealed class TwitchAuthException : InvalidOperationException { internal TwitchAuthException(string message) : base(message) { } }

    internal sealed class TwitchSession
    {
        public string ClientId, AccessToken, RefreshToken;
        private static string FilePath { get { return Path.Combine(CredentialStore.DirectoryPath,"twitch-session.dat"); } }
        internal static TwitchSession Load(string clientId)
        {
            try { var bytes=ProtectedData.Unprotect(File.ReadAllBytes(FilePath),null,DataProtectionScope.CurrentUser);try{var s=JsonConvert.DeserializeObject<TwitchSession>(Encoding.UTF8.GetString(bytes));return s.ClientId==clientId?s:null;}finally{Array.Clear(bytes,0,bytes.Length);} } catch { return null; }
        }
        internal void Save(){Directory.CreateDirectory(CredentialStore.DirectoryPath);byte[] clear=Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(this));try{SpeechOptions.AtomicWrite(FilePath,ProtectedData.Protect(clear,null,DataProtectionScope.CurrentUser));}finally{Array.Clear(clear,0,clear.Length);}}
        internal static void Remove(){if(File.Exists(FilePath))File.Delete(FilePath);}
    }
    internal sealed class TwitchRedemption { internal string Id, Username, Text; }
    internal sealed class RedemptionFilter
    {
        private readonly HashSet<string> seen=new HashSet<string>();
        private readonly Queue<string> order=new Queue<string>();
        internal TwitchRedemption Read(JObject message,string broadcaster,string reward,int maxLength)
        {
            if((string)message.SelectToken("metadata.message_type")!="notification" || (string)message.SelectToken("payload.subscription.type")!="channel.channel_points_custom_reward_redemption.add")return null;
            var e=message.SelectToken("payload.event");if(e==null || (string)e["broadcaster_user_id"]!=broadcaster || (string)e.SelectToken("reward.id")!=reward)return null;
            string status=(string)e["status"];if(status!="unfulfilled" && status!="fulfilled")return null;
            string id=(string)e["id"],text=((string)e["user_input"] ?? "").Trim();
            if(string.IsNullOrEmpty(id)||text.Length==0||text.Length>maxLength||!seen.Add(id))return null;
            order.Enqueue(id);if(order.Count>10000)seen.Remove(order.Dequeue());
            return new TwitchRedemption{Id=id,Text=text,Username=(string)e["user_name"]};
        }
    }
    internal sealed class TwitchClient : IDisposable
    {
        internal const string Redirect="http://localhost:43871/";
        private readonly HttpClient http;
        internal TwitchSession Session;
        internal string UserId, Login;
        internal TwitchClient(HttpMessageHandler handler=null){http=new HttpClient(handler??new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(25),MaxResponseContentBufferSize=2*1024*1024};}
        private static string Url(string s){return Uri.EscapeDataString(s);}
        private static string RandomCode(){byte[] b=new byte[32];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);return Base64(b);}
        private static string Base64(byte[] b){return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');}
        internal static string Challenge(string verifier){using(var sha=SHA256.Create())return Base64(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier)));}
        internal static Dictionary<string,string> Query(string target)
        {
            var result=new Dictionary<string,string>();int q=target.IndexOf('?');if(q<0)return result;
            foreach(string part in target.Substring(q+1).Split('&')){var pair=part.Split(new[]{'='},2);string k=Uri.UnescapeDataString(pair[0]);if(result.ContainsKey(k))throw new InvalidDataException();result[k]=pair.Length==2?Uri.UnescapeDataString(pair[1].Replace('+',' ')):"";}return result;
        }
        internal async Task AuthorizeAsync(string clientId,CancellationToken token)
        {
            if(string.IsNullOrWhiteSpace(clientId)||clientId.Length>100||clientId.Any(c=>!char.IsLetterOrDigit(c)))throw new InvalidOperationException(L.T("Informe o Client ID de um aplicativo público da Twitch."));
            string verifier=RandomCode(),state=RandomCode(),code=null;
            var listener=new TcpListener(IPAddress.Loopback,43871);listener.Start();
            try {
                using(var registration=token.Register(()=>listener.Stop())) {
                    Process.Start(new ProcessStartInfo("https://id.twitch.tv/oauth2/authorize?response_type=code&client_id="+Url(clientId)+"&redirect_uri="+Url(Redirect)+"&scope=channel%3Aread%3Aredemptions&state="+state+"&code_challenge_method=S256&code_challenge="+Challenge(verifier)){UseShellExecute=true});
                    while(code==null) {
                        token.ThrowIfCancellationRequested();
                        using(var socket=await listener.AcceptTcpClientAsync())
                        using(var stream=socket.GetStream())
                        using(var readTimeout=CancellationTokenSource.CreateLinkedTokenSource(token)) {
                            readTimeout.CancelAfter(TimeSpan.FromSeconds(8));
                            byte[] buffer=new byte[8192];int count=0;
                            try {
                                while(count<buffer.Length){int n=await stream.ReadAsync(buffer,count,buffer.Length-count,readTimeout.Token);if(n==0)break;count+=n;if(Encoding.ASCII.GetString(buffer,0,count).Contains("\r\n\r\n"))break;}
                            } catch(OperationCanceledException){token.ThrowIfCancellationRequested();continue;}
                            string line=Encoding.ASCII.GetString(buffer,0,count).Split('\r')[0];var parts=line.Split(' ');Dictionary<string,string> query=null;
                            try{if(parts.Length>=2 && parts[0]=="GET" && parts[1].StartsWith("/?",StringComparison.Ordinal))query=Query(parts[1]);}catch(InvalidDataException){}
                            string returned;bool valid=query!=null && query.TryGetValue("state",out returned) && returned==state;
                            string body=valid?L.T("Autorizacao recebida. Volte ao TTS 4K."):L.T("Solicitacao nao reconhecida. Volte ao TTS 4K.");
                            byte[] response=Encoding.UTF8.GetBytes("HTTP/1.1 "+(valid?"200 OK":"400 Bad Request")+"\r\nContent-Type: text/plain; charset=utf-8\r\nConnection: close\r\nContent-Length: "+Encoding.UTF8.GetByteCount(body)+"\r\n\r\n"+body);await stream.WriteAsync(response,0,response.Length,token);
                            if(valid){if(query.ContainsKey("error"))throw new InvalidOperationException(L.T("A autorização da Twitch foi recusada."));if(!query.TryGetValue("code",out code)||string.IsNullOrEmpty(code))throw new InvalidOperationException(L.T("Autorização incompleta."));}
                        }
                    }
                }
            } finally {listener.Stop();}
            Session=new TwitchSession{ClientId=clientId};
            var result=await TokenAsync(new Dictionary<string,string>{{"client_id",clientId},{"grant_type","authorization_code"},{"redirect_uri",Redirect},{"code",code},{"code_verifier",verifier}},token);
            AssignTokens(result); await ValidateAsync(token); Session.Save();
        }
        private void AssignTokens(JObject j){string access=(string)j["access_token"];if(string.IsNullOrEmpty(access))throw new InvalidOperationException(L.T("A Twitch não retornou uma sessão válida."));Session.AccessToken=access;Session.RefreshToken=(string)j["refresh_token"]??Session.RefreshToken;}
        private async Task<JObject> TokenAsync(Dictionary<string,string> fields,CancellationToken token)
        {
            using(var request=new HttpRequestMessage(HttpMethod.Post,"https://id.twitch.tv/oauth2/token")){request.Content=new FormUrlEncodedContent(fields);using(var response=await http.SendAsync(request,token)){if(response.StatusCode==HttpStatusCode.BadRequest || response.StatusCode==HttpStatusCode.Unauthorized)throw new TwitchAuthException(L.T("A autorização Twitch expirou ou foi revogada. Conecte novamente."));if(!response.IsSuccessStatusCode)throw new InvalidOperationException(L.T("Não foi possível autorizar a Twitch. Tente novamente mais tarde."));return JObject.Parse(await response.Content.ReadAsStringAsync());}}
        }
        internal async Task ValidateAsync(CancellationToken token)
        {
            for(int attempt=0;attempt<2;attempt++){
                using(var request=new HttpRequestMessage(HttpMethod.Get,"https://id.twitch.tv/oauth2/validate")){
                    request.Headers.TryAddWithoutValidation("Authorization","OAuth "+Session.AccessToken);
                    using(var response=await http.SendAsync(request,token)){
                        if(response.StatusCode==HttpStatusCode.Unauthorized && attempt==0 && !string.IsNullOrEmpty(Session.RefreshToken)){
                            AssignTokens(await TokenAsync(new Dictionary<string,string>{{"client_id",Session.ClientId},{"grant_type","refresh_token"},{"refresh_token",Session.RefreshToken}},token));Session.Save();continue;
                        }
                        if(response.StatusCode==HttpStatusCode.Unauthorized)throw new TwitchAuthException(L.T("Sessão Twitch expirada. Conecte novamente."));
                        if(!response.IsSuccessStatusCode)throw new InvalidOperationException(L.T("Não foi possível verificar a sessão Twitch. Tente novamente mais tarde."));
                        var j=JObject.Parse(await response.Content.ReadAsStringAsync());
                        if((string)j["client_id"]!=Session.ClientId || !(j["scopes"] as JArray ?? new JArray()).Values<string>().Contains("channel:read:redemptions"))throw new TwitchAuthException(L.T("Autorize a leitura de resgates na Twitch."));
                        UserId=(string)j["user_id"];Login=(string)j["login"];if(string.IsNullOrEmpty(UserId))throw new InvalidOperationException(L.T("Conecte a conta do canal."));return;
                    }
                }
            }
        }
        private async Task<JObject> ApiAsync(HttpMethod method,string path,JObject body,CancellationToken token)
        {
            using(var request=new HttpRequestMessage(method,"https://api.twitch.tv/helix/"+path)){
                request.Headers.TryAddWithoutValidation("Client-Id",Session.ClientId);request.Headers.TryAddWithoutValidation("Authorization","Bearer "+Session.AccessToken);
                if(body!=null)request.Content=new StringContent(body.ToString(Formatting.None),Encoding.UTF8,"application/json");
                using(var response=await http.SendAsync(request,token)){
                    if(!response.IsSuccessStatusCode)throw new InvalidOperationException(response.StatusCode==HttpStatusCode.Unauthorized?L.T("Sessão Twitch inválida. Reconecte a conta."):L.T("A Twitch recusou a operação. Confira se o canal tem pontos e autorize a leitura de resgates."));
                    return JObject.Parse(await response.Content.ReadAsStringAsync());
                }
            }
        }
        internal async Task<List<SpeechChoice>> RewardsAsync(CancellationToken token)
        {
            await ValidateAsync(token);var j=await ApiAsync(HttpMethod.Get,"channel_points/custom_rewards?broadcaster_id="+Url(UserId),null,token);
            return (j["data"] as JArray ?? new JArray()).Where(r=>(bool?)r["is_user_input_required"]==true).Select(r=>new SpeechChoice{Id=(string)r["id"],Name=(string)r["title"]+" · "+(string)r["cost"]+L.T(" pontos")}).ToList();
        }
        private static async Task<JObject> Receive(ClientWebSocket ws,int timeout,CancellationToken token)
        {
            using(var deadline=CancellationTokenSource.CreateLinkedTokenSource(token)){
                deadline.CancelAfter(TimeSpan.FromSeconds(timeout));using(var data=new MemoryStream()){
                    byte[] bytes=new byte[4096];WebSocketReceiveResult r;
                    do{r=await ws.ReceiveAsync(new ArraySegment<byte>(bytes),deadline.Token);if(r.MessageType!=WebSocketMessageType.Text)throw new IOException(L.T("Conexão Twitch encerrada."));data.Write(bytes,0,r.Count);if(data.Length>1024*1024)throw new InvalidDataException();}while(!r.EndOfMessage);
                    return JObject.Parse(Encoding.UTF8.GetString(data.ToArray()));
                }
            }
        }
        internal async Task ListenAsync(string reward,Action<JObject> onEvent,Action<string> status,CancellationToken token)
        {
            string url="wss://eventsub.wss.twitch.tv/ws?keepalive_timeout_seconds=30";bool transfer=false;int failures=0;DateTime validated=DateTime.MinValue; ClientWebSocket pendingSocket=null; JObject pendingWelcome=null;
            try {
            while(!token.IsCancellationRequested){
                try{
                    if(DateTime.UtcNow-validated>TimeSpan.FromMinutes(50)){await ValidateAsync(token);validated=DateTime.UtcNow;}
                    using(var ws=pendingSocket ?? new ClientWebSocket()){
                        bool handoff=pendingSocket!=null;pendingSocket=null;
                        if(!handoff) using(var deadline=CancellationTokenSource.CreateLinkedTokenSource(token)){deadline.CancelAfter(TimeSpan.FromSeconds(20));await ws.ConnectAsync(new Uri(url),deadline.Token);}
                        var welcome=pendingWelcome ?? await Receive(ws,20,token);pendingWelcome=null;if((string)welcome.SelectToken("metadata.message_type")!="session_welcome")throw new IOException();
                        string session=(string)welcome.SelectToken("payload.session.id");int keep=(int?)welcome.SelectToken("payload.session.keepalive_timeout_seconds")??30;
                        if(!transfer)await ApiAsync(HttpMethod.Post,"eventsub/subscriptions",new JObject{{"type","channel.channel_points_custom_reward_redemption.add"},{"version","1"},{"condition",new JObject{{"broadcaster_user_id",UserId},{"reward_id",reward}}},{"transport",new JObject{{"method","websocket"},{"session_id",session}}}},token);
                        transfer=false;failures=0;status(L.T("Twitch conectada · ouvindo resgates de ")+Login);
                        while(!token.IsCancellationRequested){
                            var message=await Receive(ws,Math.Max(10,Math.Min(600,keep))+5,token);string type=(string)message.SelectToken("metadata.message_type");
                            if(type=="session_reconnect"){
                                Uri next;if(!Uri.TryCreate((string)message.SelectToken("payload.session.reconnect_url"),UriKind.Absolute,out next)||next.Scheme!="wss"||next.Host!="eventsub.wss.twitch.tv"||!next.IsDefaultPort)throw new InvalidDataException();
                                pendingSocket=new ClientWebSocket();
                                using(var deadline=CancellationTokenSource.CreateLinkedTokenSource(token)){deadline.CancelAfter(TimeSpan.FromSeconds(20));await pendingSocket.ConnectAsync(next,deadline.Token);}
                                pendingWelcome=await Receive(pendingSocket,20,token);
                                if((string)pendingWelcome.SelectToken("metadata.message_type")!="session_welcome")throw new IOException();
                                url=next.AbsoluteUri;transfer=true;break;
                            }
                            if(type=="revocation")throw new InvalidOperationException(L.T("Permissão de resgates revogada. Reconecte a Twitch."));
                            if(type=="notification")onEvent(message);
                            if(DateTime.UtcNow-validated>TimeSpan.FromMinutes(50)){await ValidateAsync(token);validated=DateTime.UtcNow;}
                        }
                    }
                }catch(OperationCanceledException){if(token.IsCancellationRequested)break;failures++;transfer=false;}
                catch(InvalidOperationException){throw;}
                catch(Exception){if(token.IsCancellationRequested)break;failures++;transfer=false;}
                if(failures>0){if(pendingSocket!=null){pendingSocket.Dispose();pendingSocket=null;pendingWelcome=null;}if(failures>=5)throw new InvalidOperationException(L.T("A Twitch ficou indisponível. Clique em Iniciar resgates para tentar novamente."));url="wss://eventsub.wss.twitch.tv/ws?keepalive_timeout_seconds=30";status(L.T("Twitch desconectada. Tentando reconectar; resgates neste intervalo podem ser perdidos."));await Task.Delay(Math.Min(30,failures*3)*1000,token);}
            }
            } finally {if(pendingSocket!=null)pendingSocket.Dispose();}
        }
        public void Dispose(){http.Dispose();}
    }
}
