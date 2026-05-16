using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.UI.Helper
{
    internal class MessageBoxHelper
    {
        // 声明 API 函数
        [DllImport("user32.dll", SetLastError = true)]
        public static extern int MessageBoxTimeoutA(IntPtr hwnd, string lpText, string lpCaption, int wType, int wLangId, int dwMilliseconds);

        // 按钮和图标常量
        public const int MB_OK = 0;
        public const int MB_ICONINFORMATION = 64;

        public static void ShowAutoClose(string text, string caption, int timeoutMilliseconds)
        {
            // 调用 API
            // 参数说明：句柄, 文本, 标题, 类型(按钮+图标), 语言(0), 超时时间(毫秒)
            int result = MessageBoxTimeoutA(IntPtr.Zero, text, caption, MB_OK | MB_ICONINFORMATION, 0, timeoutMilliseconds);

            // 如果超时关闭，返回值通常是 32000
            if (result == 32000)
            {
                Console.WriteLine("消息框已超时自动关闭");
            }
        }
    }
}
