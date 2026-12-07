using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using TTS;

internal static class StudioTests
{
    private static int checks;
    private static void Check(bool test,string name){if(!test)throw new Exception(name);checks++;Console.WriteLine("PASS: "+name);}
    private sealed class Handler:HttpMessageHandler
    {
        internal Func<HttpRequestMessage,Task<HttpResponseMessage>> Send;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage r,CancellationToken t){return Send(r);}
    }
    private static HttpResponseMessage Json(string text,HttpStatusCode status=HttpStatusCode.OK){return new HttpResponseMessage(status){Content=new StringContent(text)};}
    private static JObject Event(string id="r1",string reward="reward",string user="channel",string text="Olá",string status="unfulfilled")
    {
        var evt=new JObject { ["id"]=id,["broadcaster_user_id"]=user,["reward"]=new JObject{["id"]=reward},["user_input"]=text,["user_name"]="Viewer",["status"]=status };
        return new JObject { ["metadata"]=new JObject{["message_type"]="notification"},["payload"]=new JObject{["subscription"]=new JObject{["type"]="channel.channel_points_custom_reward_redemption.add"},["event"]=evt}};
    }
    internal static async Task Run()
    {
        var options=new SpeechOptions{MinimizeToTray=true,CloseToTray=true,AlwaysOnTop=true,VolumePercent=42,Muted=true,TwitchClientId="client",TwitchRewardId="reward"};options.Save();var restored=SpeechOptions.Load();
        Check(restored.CloseToTray && restored.MinimizeToTray && restored.AlwaysOnTop && restored.VolumePercent==42 && restored.Muted,"tray and volume persist independently");
        options.VolumePercent=900;options.Save();Check(SpeechOptions.Load().VolumePercent==100,"invalid persisted volume clamped");
        byte[] wave=ElevenLabsClient.PcmToWave(new byte[48000],0);var pcm=WaveData.Parse(wave);Check(pcm.SampleRate==24000 && pcm.Channels==1 && pcm.Samples.Length==48000,"WAV parser validates PCM layout");
        foreach(byte[] invalid in new[]{new byte[3],new byte[44]}){try{WaveData.Parse(invalid);throw new Exception("invalid WAV accepted");}catch(InvalidDataException){Check(true,"invalid WAV rejected");}}
        var truncated=(byte[])wave.Clone();truncated[40]=255;truncated[41]=255;truncated[42]=255;truncated[43]=127;try{WaveData.Parse(truncated);throw new Exception("invalid size accepted");}catch(InvalidDataException){Check(true,"oversized WAV chunk rejected");}
        using(var player=new WavePlayer()){player.Play(wave,0);Check(player.IsPlaying,"native silent playback starts");player.TogglePause();Check(player.Paused,"native playback pauses");player.SetVolume(0);player.TogglePause();Check(!player.Paused,"native playback resumes");player.Stop();Check(!player.IsPlaying,"native playback releases buffers");player.Play(wave,0);player.Stop();Check(!player.IsPlaying,"cached WAV can replay on fresh handle");}
        Check(TwitchClient.Challenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk")=="E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM","PKCE matches RFC test vector");
        Check(TwitchClient.Query("/?code=a%2Bb&state=c")["code"]=="a+b","OAuth callback decoding");
        try{TwitchClient.Query("/?state=one&state=two");throw new Exception("duplicate state accepted");}catch(InvalidDataException){Check(true,"duplicate OAuth state rejected");}
        var filter=new RedemptionFilter();Check(filter.Read(Event(),"channel","reward",300).Text=="Olá","selected reward enters queue");Check(filter.Read(Event(),"channel","reward",300)==null,"duplicate redemption ignored");
        Check(filter.Read(Event("r2","wrong"),"channel","reward",300)==null,"other reward ignored");Check(filter.Read(Event("r3","reward","wrong"),"channel","reward",300)==null,"other broadcaster ignored");Check(filter.Read(Event("r4",text:"long message"),"channel","reward",3)==null,"oversized message ignored");Check(filter.Read(Event("r5",status:"canceled"),"channel","reward",300)==null,"canceled redemption ignored");Check(filter.Read(Event("r6",status:"fulfilled"),"channel","reward",300)!=null,"skip-queue fulfilled reward supported");
        new TwitchSession{ClientId="client",AccessToken="test-access",RefreshToken="test-refresh"}.Save();Check(TwitchSession.Load("client").AccessToken=="test-access" && TwitchSession.Load("other")==null,"encrypted session bound to client ID");
        int requests=0;
        using(var client=new TwitchClient(new Handler{Send=r=>{requests++;if(r.RequestUri.Host=="id.twitch.tv")return Task.FromResult(Json("{\"client_id\":\"client\",\"user_id\":\"channel\",\"login\":\"test\",\"scopes\":[\"channel:read:redemptions\"]}"));Check(r.Headers.Authorization.ToString()=="Bearer test-access","API receives scoped bearer token");return Task.FromResult(Json("{\"data\":[{\"id\":\"text\",\"title\":\"TTS\",\"cost\":100,\"is_user_input_required\":true},{\"id\":\"no-text\",\"is_user_input_required\":false}]}"));}})){
            client.Session=TwitchSession.Load("client");var rewards=await client.RewardsAsync(CancellationToken.None);Check(rewards.Count==1 && rewards[0].Id=="text" && requests==2,"validate session then filter rewards requiring text");
        }
        using(var client=new TwitchClient(new Handler{Send=r=>Task.FromResult(Json("{\"client_id\":\"wrong\",\"user_id\":\"channel\",\"scopes\":[]}"))})){
            client.Session=TwitchSession.Load("client");try{await client.ValidateAsync(CancellationToken.None);throw new Exception("wrong client accepted");}catch(InvalidOperationException){Check(true,"wrong client and missing scope rejected");}
        }
        TwitchSession.Remove();Check(TwitchSession.Load("client")==null,"disconnect removes stored session");
        Console.WriteLine("Studio/Twitch: "+checks+" checks passed; no live API calls. Native playback used silence.");
    }
}
