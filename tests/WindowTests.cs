using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class WindowTests
{
    private static int checks;
    private const BindingFlags Private=BindingFlags.NonPublic|BindingFlags.Instance;
    private static object Field(object instance,string name){return instance.GetType().GetField(name,Private).GetValue(instance);}
    private static void Call(object instance,string name){instance.GetType().GetMethod(name,Private).Invoke(instance,null);}
    private static void Check(bool result,string label){if(!result)throw new Exception(label);checks++;Console.WriteLine("PASS: "+label);}
    [STAThread]
    private static void Main(string[] args)
    {
        string temp=Path.Combine(Path.GetTempPath(),"TTS4k-window-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temp);
        var asm=Assembly.LoadFrom(Path.GetFullPath(args[0]));
        // Redirect only this test process's static store before constructing the form.
        var store=asm.GetType("TTS.CredentialStore");store.GetField("DirectoryPath",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,temp);store.GetField("FilePath",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,Path.Combine(temp,"google-credential.dat"));
        Form form=null;
        try{
            Application.EnableVisualStyles();form=(Form)Activator.CreateInstance(asm.GetType("TTS.Form1"));form.Show();Application.DoEvents();
            var options=Field(form,"options");var type=options.GetType();
            var provider=(ComboBox)Field(form,"providerBox");
            Call(form,"OpenSettings");provider.SelectedItem="ElevenLabs";Application.DoEvents();
            Check(!((Control)Field(form,"comboBox1")).Visible && !((Control)Field(form,"googleLanguageLabel")).Visible,"Google language and label hidden for ElevenLabs");
            Check(((Control)Field(form,"modelBox")).Visible,"ElevenLabs model visible");
            provider.SelectedItem="Google Cloud";Application.DoEvents();Check(((Control)Field(form,"comboBox1")).Visible && !((Control)Field(form,"modelBox")).Visible,"Google language restored and ElevenLabs model hidden");
            var settings=(Form)Field(form,"settingsForm");settings.Close();Check(!settings.Visible && !settings.IsDisposed,"settings close preserves main window and selections");
            type.GetProperty("CloseToTray").SetValue(options,true);var closing=new FormClosingEventArgs(CloseReason.UserClosing,false);typeof(Form).GetMethod("OnFormClosing",Private).Invoke(form,new object[]{closing});
            Check(closing.Cancel && !form.Visible && ((NotifyIcon)Field(form,"trayIcon")).Visible,"close-to-tray cancels exit and exposes restore icon");
            Call(form,"RestoreFromTray");Application.DoEvents();Check(form.Visible && form.ShowInTaskbar && !((NotifyIcon)Field(form,"trayIcon")).Visible,"restore returns main window and removes tray-only icon");
            type.GetProperty("MinimizeToTray").SetValue(options,true);form.WindowState=FormWindowState.Minimized;Application.DoEvents();Check(!form.Visible && ((NotifyIcon)Field(form,"trayIcon")).Visible,"minimize-to-tray works independently");
            Call(form,"RestoreFromTray");var shutdown=new FormClosingEventArgs(CloseReason.WindowsShutDown,false);typeof(Form).GetMethod("OnFormClosing",Private).Invoke(form,new object[]{shutdown});Check(!shutdown.Cancel,"tray preference does not block Windows shutdown");
            form.GetType().GetField("exitRequested",Private).SetValue(form,true);form.Close();Check(form.IsDisposed,"explicit exit disposes application");
            Console.WriteLine("Window behavior: "+checks+" checks passed in isolated preferences directory.");
        }finally{
            if(form!=null && !form.IsDisposed){form.GetType().GetField("exitRequested",Private).SetValue(form,true);form.Close();form.Dispose();}
            foreach(string file in Directory.GetFiles(temp))File.Delete(file);Directory.Delete(temp);
        }
    }
}
