using HBHTHPPercolation.UI;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HBHTHPPercolation
{
    internal static class Program
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            NLog.GlobalDiagnosticsContext.Set("logDirectory", "D:\\logs");
            logger.Info("应用程序启动");
            //1.设置未处理异常模式（强制将异常路由到ThreadException事件）
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            //2.捕获UI线程异常（防止页面开始或闪退）
            Application.ThreadException += Application_ThreadException;
            //3.捕获非UI线程（后台）的异常


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            form = new MainForm();
           Application.Run(form);
             // Application.Run(new FormEquizData());
            logger.Info("应用程序启动完成");
        }

       public static MainForm form { get; set; }
        private static void Application_ThreadException(Object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Exception ex = e.Exception;
         //   MessageBox.Show($"发生错误{ex.Message}", "系统错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
         logger.Error(ex.ToString());

        }

        private static void CurrentDomain_UnhandleException(Object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            bool isTerminating = e.IsTerminating;

        }

        
    }
}
