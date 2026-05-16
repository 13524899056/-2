using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.TOOL
{
    internal class ModbusConvert
    {
        /// <summary>
        /// 将两个 ushort 转换为 float
        /// </summary>
        /// <param name="high">高16位寄存器 (通常是第一个读取的寄存器)</param>
        /// <param name="low">低16位寄存器 (通常是第二个读取的寄存器)</param>
        /// <returns>浮点数</returns>
        public static float ConvertToFloat(ushort high, ushort low)
        {
            // 1. 将高16位左移16位，然后与低16位进行“或”运算
            // 这一步将两个 16位 拼成一个 32位 整数
            uint combined = ((uint)high << 16) | (uint)low;

            // 2. 将 32位整数 转换为字节数组
            byte[] bytes = BitConverter.GetBytes(combined);

            // 3. 将字节数组 转换为 float
            return BitConverter.ToSingle(bytes, 0);
        }

        public static ushort[] ConverToUShort(float f)
        {
            //1.将 float 的内存数据按位转换为 int（都是 32 位）
            int intValue = BitConverter.ToInt32(BitConverter.GetBytes(f), 0);

            // 2. 通过位运算拆分出低 16 位和高 16 位
            ushort low = (ushort)(intValue & 0xFFFF);        // 取低 16 位
            ushort high = (ushort)((intValue >> 16) & 0xFFFF); // 取高 16 位

            return new ushort[] { high, low }; ;
        }
    }
}
