using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using RpToolsNs;

namespace WS980ToMqtt
{
    internal static class Program
    {
        /// <summary>
        /// Der Haupteinstiegspunkt für die Anwendung.
        /// </summary>
        static void Main(string[] args)
        {
            MyLogger.Init("Ws980ToMqttService",useFirstOccurenceListePara: false);
            MyLogger.LogLevelEnum = LogLevelType.Info;
            MyLogger.AddEmailToInform("R.Petzoldt@web.de");

            // Abstürze protokollieren: sonst endet der Prozess (z.B. bei einer Exception im
            // Startup-Code auf dem Worker-Thread) ohne jede Log-Zeile zur Ursache.
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                MyLogger.Critical("UNHANDLED EXCEPTION (Terminating=" + e.IsTerminating + "): " + (ex != null ? ex.Message : e.ExceptionObject));
                if (ex != null)
                    MyLogger.LogException("UnhandledException", ex);
            };
            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                MyLogger.Err("Unobserved Task Exception: " + e.Exception.Message);
                MyLogger.LogException("UnobservedTaskException", e.Exception);
                e.SetObserved();
            };

            try
            {
                if ((args.GetLength(0) > 0) && (args[0] == @"/debug" || args[0] == "-debug"))
                {
                    MainProcedure mp = new MainProcedure();
                    Console.WriteLine("\t\t+------------------------------+");
                    Console.WriteLine("\t\t|                              |");
                    Console.WriteLine("\t\t|     Ws980ToMqttService       |");
                    Console.WriteLine("\t\t|                              |");
                    Console.WriteLine("\t\t+------------------------------+");
                    Console.WriteLine("\t\t|                     (c) RrPt |");
                    Console.WriteLine("\t\t+------------------------------+");
                    MyLogger.Info("Debugmodus (kein Service)");
                    //MyLogger.SendMail("Test von WS...1", "mailinhalt", "R.Petzoldt@web.de");
                    mp.Start();
                }
                else
                {
                    ServiceBase[] ServicesToRun;
                    ServicesToRun = new ServiceBase[]
                    {
                        new Ws980ToMqttService()
                    };
                    MyLogger.Info("Run Service");
                    ServiceBase.Run(ServicesToRun);
                }
            }
            catch (Exception eX)
            {
                MyLogger.Critical(eX.Message);
                if (eX.InnerException != null)
                {
                    MyLogger.CriticalM(eX.InnerException.Message);
                }
            }
        }
    }
}
