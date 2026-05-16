using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL
{
    internal class SerialPortHelper
    {
        public static List<String> getAvailablePortNames()
        {
            List<string> availablePorts = new List<string>();
            string[] portNames = SerialPort.GetPortNames();

            foreach (string portName in portNames)
            {
                if (IsPortAvailable(portName))
                {
                    availablePorts.Add(portName);
                }
            }

            Console.WriteLine("真正可用的串口：");
            foreach (string port in availablePorts)
            {
                Console.WriteLine(port);
            }

            return availablePorts;
        }

        /// <summary>
        /// 尝试打开串口以验证其是否真正可用
        /// </summary>
        /// <param name="portName">串口名称，如 "COM3"</param>
        /// <returns>如果端口可用则返回 true，否则返回 false</returns>
        static bool IsPortAvailable(string portName)
        {
            SerialPort sp = new SerialPort(portName);
            try
            {
                sp.Open();
                // 成功打开，说明端口可用
                return true;
            }
            catch
            {
                // 打开失败，说明端口不可用
                return false;
            }
            finally
            {
                // 确保无论成功与否都关闭并释放资源
                if (sp.IsOpen)
                {
                    sp.Close();
                }
                sp.Dispose();
            }
        }
        /**
         * 获取第一个可以串口
         * */
        public static SerialPort getAvaliableSerialPort()
        {
            SerialPort serialPort = null;
            List<String> portNames = getAvailablePortNames();
            if (portNames != null && portNames.Count > 0)
            {
                String portName = portNames[0];
                serialPort = new SerialPort(portName);
            }


            return serialPort;
        }

        public static String getFirstAvaliableSerialPortName()
        {
            SerialPort serialPort = null;
            List<String> portNames = getAvailablePortNames();
            if (portNames != null && portNames.Count > 0)
            {
                return portNames[0];
            }
            else
            {
                return null;
            }

        }
    }
}
