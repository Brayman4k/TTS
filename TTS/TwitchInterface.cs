using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TTS
{
    public partial class Form1
    {
        private TwitchClient twitch;
        private CancellationTokenSource twitchOperation;
        private readonly Queue<TwitchRedemption> redemptionQueue=new Queue<TwitchRedemption>();
        private readonly RedemptionFilter redemptionFilter=new RedemptionFilter();
        private Label twitchAccount;
        private ComboBox twitchRewards;
        private Button twitchConnect,twitchListen,twitchDisconnect,queueToggle;
        private Label twitchStatus,queueStatus;
        private bool queuePaused,processingRedemption;
        private void BuildTwitchSettings()
        {
            var page=new Panel {Text="Twitch",BackColor=StudioTheme.Surface,Padding=new Padding(18)};settingsTabs.TabPages.Add(page);
            var grid=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=9};grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,140));grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));page.Controls.Add(grid);
            foreach(int height in new[]{76,36,46,40,40,38,46,42})grid.RowStyles.Add(new RowStyle(SizeType.Absolute,height));grid.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            var intro=StudioTheme.Label(L.T("Conecte a conta do canal e escolha uma recompensa que peça uma mensagem. Cada resgate entra na fila de leitura."),10);grid.Controls.Add(intro,0,0);grid.SetColumnSpan(intro,2);
            grid.Controls.Add(StudioTheme.Label(L.T("Conta do canal")),0,1);twitchAccount=StudioTheme.Label(L.T("Não conectada"));grid.Controls.Add(twitchAccount,1,1);
            twitchConnect=new StudioButton{Dock=DockStyle.Fill};StudioTheme.Button(twitchConnect,L.T("Conectar com Twitch"));twitchConnect.Click+=async(s,e)=>await ConnectTwitch();grid.Controls.Add(twitchConnect,1,2);
            grid.Controls.Add(StudioTheme.Label(L.T("Recompensa")),0,3);twitchRewards=new ComboBox();StudioTheme.Combo(twitchRewards);grid.Controls.Add(twitchRewards,1,3);
            var readName=new CheckBox{Text=L.T("Ler o nome de quem resgatou"),Checked=options.TwitchReadUsername,Dock=DockStyle.Fill,ForeColor=StudioTheme.Text};readName.CheckedChanged+=(s,e)=>{options.TwitchReadUsername=readName.Checked;SavePreferences();};grid.Controls.Add(readName,1,4);
            grid.Controls.Add(StudioTheme.Label(L.T("Limite de texto")),0,5);var limit=new NumericUpDown{Minimum=30,Maximum=1000,Value=Math.Max(30,Math.Min(1000,options.TwitchMaxLength)),Dock=DockStyle.Fill};StudioTheme.Number(limit);limit.ValueChanged+=(s,e)=>{options.TwitchMaxLength=(int)limit.Value;SavePreferences();};grid.Controls.Add(limit,1,5);
            twitchListen=new StudioButton{Dock=DockStyle.Fill,Enabled=false};StudioTheme.Button(twitchListen,L.T("Iniciar resgates"),true);twitchListen.Click+=async(s,e)=>await ListenTwitch();grid.Controls.Add(twitchListen,1,6);
            twitchDisconnect=new StudioButton{Dock=DockStyle.Fill};StudioTheme.Button(twitchDisconnect,L.T("Desconectar e limpar sessão"));twitchDisconnect.Click+=(s,e)=>DisconnectTwitch();grid.Controls.Add(twitchDisconnect,1,7);
            twitchStatus=StudioTheme.Label(L.T("Faça login no navegador. Sua senha nunca é informada ao TTS 4K."),9);twitchStatus.ForeColor=StudioTheme.Muted;grid.Controls.Add(twitchStatus,0,8);grid.SetColumnSpan(twitchStatus,2);
            twitchRewards.SelectedIndexChanged+=(s,e)=>{var reward=twitchRewards.SelectedItem as SpeechChoice;if(reward!=null){options.TwitchRewardId=reward.Id;SavePreferences();}};
        }
        private Control BuildQueuePanel()
        {
            var panel=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,Padding=new Padding(0,10,0,0)};panel.RowStyles.Add(new RowStyle(SizeType.Absolute,38));panel.RowStyles.Add(new RowStyle(SizeType.Absolute,44));panel.RowStyles.Add(new RowStyle(SizeType.Absolute,44));
            queueStatus=StudioTheme.Label(L.T("Fila Twitch · 0 mensagens"),9);queueStatus.ForeColor=StudioTheme.Muted;panel.Controls.Add(queueStatus,0,0);
            queueToggle=new StudioButton{Dock=DockStyle.Fill};StudioTheme.Button(queueToggle,L.T("Pausar fila"));queueToggle.Click+=(s,e)=>{queuePaused=!queuePaused;RefreshQueue();};panel.Controls.Add(queueToggle,0,1);
            var clear=new StudioButton{Dock=DockStyle.Fill};StudioTheme.Button(clear,L.T("Limpar fila"));clear.Click+=(s,e)=>{redemptionQueue.Clear();RefreshQueue();};panel.Controls.Add(clear,0,2);return panel;
        }
        private void RefreshQueue(){if(queueStatus!=null){queueStatus.Text=L.T("Fila Twitch · ")+redemptionQueue.Count+L.T(" pendentes");queueToggle.Text=queuePaused?L.T("Retomar fila"):L.T("Pausar fila");}}
        private async Task ConnectTwitch(bool interactive = true)
        {
            if(twitchOperation!=null)return;
            string clientId=System.Configuration.ConfigurationManager.AppSettings["TwitchClientId"];
            if(string.IsNullOrWhiteSpace(clientId)){twitchStatus.Text=L.T("O login será habilitado após o cadastro do TTS 4K na Twitch. Esta versão de teste ainda não está configurada.");return;}
            var savedSession = TwitchSession.Load(clientId.Trim());
            if (!interactive && savedSession == null) return;
            twitchOperation=new CancellationTokenSource(TimeSpan.FromMinutes(interactive ? 5 : 1));var current=twitchOperation;
            twitchRewards.Items.Clear();
            twitchConnect.Enabled=twitchListen.Enabled=false;twitchStatus.Text=interactive ? L.T("Conectando. Se solicitado, autorize a conta no navegador.") : L.T("Restaurando sessão Twitch salva…");
            try{
                if(twitch!=null)twitch.Dispose();twitch=new TwitchClient();twitch.Session=savedSession;
                if(twitch.Session==null)await twitch.AuthorizeAsync(clientId.Trim(),current.Token);
                List<SpeechChoice> rewards;
                try { rewards = await twitch.RewardsAsync(current.Token); }
                catch (TwitchAuthException) {
                    if (!interactive) throw;
                    await twitch.AuthorizeAsync(clientId.Trim(), current.Token);
                    rewards = await twitch.RewardsAsync(current.Token);
                }
                current.Token.ThrowIfCancellationRequested();
                string saved=options.TwitchRewardId;twitchRewards.Items.Clear();twitchRewards.Items.AddRange(rewards.Cast<object>().ToArray());twitchRewards.SelectedItem=rewards.FirstOrDefault(r=>r.Id==saved);
                twitchAccount.Text=twitch.Login;twitchConnect.Text=L.T("Atualizar recompensas");
                twitchStatus.Text=L.T("Conectado: ")+twitch.Login+". "+rewards.Count+L.T(" recompensas com texto disponíveis.");
            }catch(Exception ex){if(!IsDisposed)twitchStatus.Text=TwitchError(ex,current.Token);}
            finally{if(twitchOperation==current)twitchOperation=null;current.Dispose();if(!IsDisposed){twitchConnect.Enabled=true;twitchListen.Enabled=twitch!=null && twitchRewards.Items.Count>0;}}
        }
        private async Task ListenTwitch()
        {
            if(twitchOperation!=null){twitchOperation.Cancel();return;}
            var reward=twitchRewards.SelectedItem as SpeechChoice;
            if(twitch==null || reward==null){twitchStatus.Text=L.T("Selecione uma recompensa.");return;}
            if(!HasCredential || voiceBox.SelectedItem==null || (IsEleven && modelBox.SelectedItem==null)){twitchStatus.Text=L.T("Configure uma voz em Voz e API antes de iniciar.");return;}
            twitchOperation=new CancellationTokenSource();var current=twitchOperation;queuePaused=false;RefreshQueue();
            twitchConnect.Enabled=twitchRewards.Enabled=false;twitchListen.Text=L.T("Parar de receber resgates");
            try{
                await twitch.ListenAsync(reward.Id,message=>{
                    if(current.IsCancellationRequested || IsDisposed)return;
                    var item=redemptionFilter.Read(message,twitch.UserId,reward.Id,options.TwitchMaxLength);
                    if(item==null)return;
                    if(redemptionQueue.Count>=30){twitchStatus.Text=L.T("Fila cheia (30). Novo resgate não adicionado; confira no painel Twitch.");return;}
                    redemptionQueue.Enqueue(item);RefreshQueue();
                },status=>{if(!IsDisposed)twitchStatus.Text=status;},current.Token);
            }catch(Exception ex){if(!IsDisposed)twitchStatus.Text=TwitchError(ex,current.Token);}
            finally{if(twitchOperation==current)twitchOperation=null;current.Dispose();queuePaused=true;if(!IsDisposed){twitchListen.Text=L.T("Iniciar resgates");twitchConnect.Enabled=twitchRewards.Enabled=true;RefreshQueue();}}
        }
        private static string TwitchError(Exception ex,CancellationToken token){return token.IsCancellationRequested?L.T("Conexão cancelada ou tempo limite atingido."):ex is InvalidOperationException?ex.Message:L.T("Não foi possível conectar à Twitch. Confira a internet e tente novamente.");}
        private void DisconnectTwitch()
        {
            if(twitchOperation!=null)twitchOperation.Cancel();queuePaused=true;redemptionQueue.Clear();RefreshQueue();
            try{TwitchSession.Remove();twitchAccount.Text=L.T("Não conectada");twitchConnect.Text=L.T("Conectar com Twitch");twitchRewards.Items.Clear();twitchListen.Enabled=false;twitchStatus.Text=L.T("Sessão local removida. Para revogar o acesso, use Conexões na Twitch.");}catch(Exception){twitchStatus.Text=L.T("Não foi possível remover a sessão local.");}
        }
        private async Task ProcessRedemption()
        {
            if(queuePaused || processingRedemption || busy || falador.IsPlaying || redemptionQueue.Count==0)return;
            if(!HasCredential || voiceBox.SelectedItem==null || (IsEleven && modelBox.SelectedItem==null)){queuePaused=true;RefreshQueue();credentialStatus.Text=L.T("Fila pausada. Selecione uma voz nas configurações.");return;}
            processingRedemption=true;var item=redemptionQueue.Dequeue();RefreshQueue();
            try{await SpeakAsync(item.Text,options.TwitchReadUsername?item.Username:null);}finally{processingRedemption=false;}
        }
    }
}
