using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace ApiTestAi
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ApiTestForm());
        }


        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            LogException(e.Exception, "ThreadException");
            MessageBox.Show("发生未处理异常（线程），已记录日志。");
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            LogException(ex, "UnhandledException");
            MessageBox.Show("发生未处理异常，程序将退出。");
        }

        private static void LogException(Exception ex, string type)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash.log");
                File.AppendAllText(path,
                    $"[{DateTime.Now}] {type}: {ex?.Message}\r\n{ex?.StackTrace}\r\n--------\r\n");
            }
            catch { }
        }
    }
}
