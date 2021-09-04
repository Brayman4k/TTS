using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.Threading;
using System.Diagnostics;

namespace TTS
{
    static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]

        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Mutex mutex = new Mutex(false, appGuid);


            string[] args = Environment.GetCommandLineArgs();

            if (!mutex.WaitOne(0, false))
            {
                var form = new Form1(args[1], args[2], args[3]);
                
                form.AtualizarTextoTTS(args[1], args[2], args[3]);
                //Process[] pname = Process.GetProcessesByName(AppDomain.CurrentDomain.FriendlyName.Remove(AppDomain.CurrentDomain.FriendlyName.Length - 4));
                //if (pname.Length > 1)
                //{
                //    pname.Where(p => p.Id != Process.GetCurrentProcess().Id).First().Kill();
                //}
            }
            else
            {

                if (args.Count() > 1)
                {

                    LerMensagemParametro(args);
                }
                else
                    Application.Run(new Form1());
            }
        }

        private static void LerMensagemParametro(string[] args)
        {
            var texto = args[1];
            var usuario = args[2];

            var lingua = "";
            if (args.Count() > 3)
                lingua = args[3];

            Application.Run(new Form1(texto, usuario, lingua));
        }

        private static string appGuid = "c0a76b5a-12ab-45c5-b9d9-d693faa6e7b9";
    }
}
