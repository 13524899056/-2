using Modbus.Device;
using NLog;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL
{
    internal class ModbusRtu
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private SerialPort _serialPort;

        private String portName = "COM1";

        int baudRAte = 9600;

        private IModbusSerialMaster _master;
        public void Connect(int baudRate = 9600)
        {
            try

            {
                portName = SerialPortHelper.getFirstAvaliableSerialPortName();
                //电脑强制使用com1
                portName = "COM1";
                logger.Info("使用的串口：{portName}",portName);
                // 1. 初始化串口参数
                // 注意：parity, dataBits, stopBits 必须与从站设备完全一致
                _serialPort = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = 3000,  // 读取超时时间
                    WriteTimeout = 3000  // 写入超时时间
                };

                _serialPort.Open();

                // 2. 创建 Modbus RTU 主站
                _master = ModbusSerialMaster.CreateRtu(_serialPort);

                // 设置重试次数，工业现场建议设置 2-3 次
                _master.Transport.Retries = 3;

                logger.Info("串口连接成功");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"串口连接失败: {ex.Message}");
                logger.Info($"串口连接失败: {ex.Message}");

            }
        }

        private void Connect()
        {
            Connect(baudRAte);
        }
        /// <summary>
        /// 读取保持寄存器 (功能码 03)
        /// </summary>
        /// <param name="slaveId">从站地址 (1-247)</param>
        /// <param name="startAddress">起始地址 (0-based)</param>
        /// <param name="numberOfPoints">读取数量</param>
        public async Task<ushort[]> ReadRegisters(byte slaveId, ushort startAddress, ushort numberOfPoints)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                Connect();
                if (_master == null)
                {
                    logger.Error("串口master为空！");
                    return null;
                }
            }

            try
            {

                // 读取数据
                return await _master.ReadHoldingRegistersAsync(slaveId, startAddress, numberOfPoints);
            }
            catch (TimeoutException)
            {
                
                if (slaveId == 1)
                {
                    logger.Info("读取压力通信超时，请检查接线或从站状态");
                }
                if (slaveId == 2)
                {
                    logger.Info("读取流量计1通信超时，请检查接线或从站状态");
                }
                if (slaveId == 3)
                {
                    logger.Info("读取流量计2通信超时，请检查接线或从站状态");
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取错误+slaveId=: {ex.Message}");
                logger.Info($"读取错误slaveId={slaveId}: {ex.Message}");
                return null;
            }
        }

        public async Task<ushort[]> ReadRegistersAsync(byte slaveId, ushort startAddress, ushort numberOfPoints)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                Connect();
            }
            if (_master == null)
            {
                logger.Error("串口master为空！");
                return null;
            }
            try
            {

                // 读取数据
                return await _master.ReadHoldingRegistersAsync(slaveId, startAddress, numberOfPoints);
            }
            catch (TimeoutException)
            {
                Console.WriteLine("通信超时，请检查接线或从站状态");
                logger.Info("通信超时，请检查接线或从站状态");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取错误: {ex.Message}");
                logger.Info($"读取错误: {ex.Message}");
                return null;
            }
        }


        /// <summary>
        /// 写入单个寄存器 (功能码 06)
        /// </summary>
        public void WriteRegister(byte slaveId, ushort address, ushort value)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                Connect();
            }
            if (_master == null)
            {
                logger.Error("串口master为空！");
                return ;
            }
            _master.WriteSingleRegister(slaveId, address, value);
        }
        /**
         * *x=写多个寄存器
         */
        public void WriteMultipleRegisters(byte slaveId, ushort address, ushort[] value)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                Connect();
            }
            if (_master == null)
            {
                logger.Error("串口master为空！");
                return ;
            }
            _master.WriteMultipleRegisters(slaveId, address, value);
        }
        /**
         * 写Q
         */
        public void WriteCoil(byte slaveId, ushort address, bool value)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                Connect();
            }
            if (_master == null)
            {
                logger.Error("串口master为空！");
                return ;
            }
            _master.WriteSingleCoil(slaveId, address, value);
        }

        public void WriteCoils(byte slaveId, ushort address, bool[] value)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                Connect();
            }
            if (_master == null)
            {
                logger.Error("串口master为空！");
                return ;
            }
            _master.WriteMultipleCoilsAsync(slaveId, address, value);
        }
        public void Dispose()
        {
            _master.Dispose();
            _serialPort.Close();
            _serialPort.Dispose();
        }


    }
}
