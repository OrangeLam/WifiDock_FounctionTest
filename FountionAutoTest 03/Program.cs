using FountionAutoTest.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FountionAutoTest
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// 

        [STAThread]
        static void Main()
        {
           // 处理未捕获的异常
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            // 处理UI线程异常
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            // 处理非UI线程异常
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(AppDomain_UnhandledException);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            TraceLogListener.InitLog();
            Application.Run(new MainForm());
        }
        /// <summary>
        /// 处理非UI线程异常.
        /// </summary>
        /// <param name="sender">sender.</param>
        /// <param name="e">e.</param>
        private static void AppDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception error = e.ExceptionObject as Exception;
            string strDataInfo = "出现未处理的异常：";
            
            if(error != null )
            {
                string logInfo = string.Format(strDataInfo + " Application UnhandledException:{0};\n\r堆栈信息:{1}",error.Message, error.StackTrace);
                Trace.WriteLine(logInfo);
              
            }
            else
            {
                Trace.WriteLine($" Application UnhandledException:{e}");
            }

        }
        /// <summary>
        /// 处理UI线程异常.
        /// </summary>
        /// <param name="sender">sender.</param>
        /// <param name="e">e.</param>
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            string errorMessageStackTrace = $"UI线程异常:StackTrace{e.Exception.StackTrace.ToString()}";
            string errorMessageExceptionMessage = $"UI线程异常:ExceptionObject{e.Exception.Message.ToString()}";
            Trace.WriteLine(errorMessageStackTrace);
            Trace.WriteLine(errorMessageExceptionMessage);
        }
    }
}
