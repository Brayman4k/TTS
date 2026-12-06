using System;
using System.Windows.Forms;
namespace TTS
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 0) Application.Run(new Form1());
            else Application.Run(new Form1(args[0], args.Length > 1 ? args[1] : "",
                args.Length > 2 ? args[2] : "Portugues-BR"));
        }
    }
}
