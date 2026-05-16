using Modbus.Device;
using NLog;
using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL
{
    internal class ModbusTcpHelper
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();


        private String ip = "192.168.1.180";

        private int port = 502;

        private ModbusIpMaster _master;

        private static ModbusTcpHelper instance;
        private ModbusTcpHelper()
        {
            Connect();
        }


        public static ModbusTcpHelper getInstance()
        {
            if (instance == null)
            {
                instance = new ModbusTcpHelper();
            }
            return instance;
        }

        TcpClient client = null;
        public void Connect()
        {

            client = new TcpClient();
            client.ReceiveTimeout = 1000;
            client.SendTimeout = 1000;
            try
            {
                client.Connect(ip, port);
                _master = ModbusIpMaster.CreateIp(client);
            }
            catch (Exception e)
            {
                logger.Error("连接mcgs:"+e.Message);
            }
            logger.Info("连接mcgs!");
        }

        public async Task<ushort[]> ReadMultiAsync(byte slaveId, ushort startAddress, ushort number)
        {
            long start = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); ;
            try
            {
                ushort[] tempData = _master.ReadHoldingRegisters(slaveId, startAddress, number);

                long end = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); ;
                logger.Info(@"call mcsg cost={ cost}", end - start);
                return tempData;
            }
            catch (InvalidOperationException e)
            {
                logger.Info(e.Message);
                _master.Dispose();
                client.Dispose();
                Connect();
                ushort[] tempData = await _master.ReadHoldingRegistersAsync(slaveId, startAddress, number);
                return tempData;
            }

        }

        public async Task WriteSingle(ushort address, ushort value)
        {
            logger.Info(@"写mcgsaddress = {address},value = {value}", address, value);
            TcpClient client1 = new TcpClient();
            ModbusIpMaster _master1 = null;
            try
            {

                client1.ReceiveTimeout = 1000;
                client1.SendTimeout = 1000;

                client1.Connect(ip, port);
                _master1 = ModbusIpMaster.CreateIp(client1);
                await _master1.WriteSingleRegisterAsync(1,address, value);
            }
            catch (InvalidOperationException e)
            {

            }
            finally
            {
                if (_master1 != null)
                {
                    _master1.Dispose();
                }
                _master1.Dispose();
                client1.Dispose();
            }
            return;
        }

        public async Task WriteMultiple(ushort address, ushort[] value)
        {
            logger.Info(@"写mcgsaddress = {address},value = {value}", address, value);
            TcpClient client1 = new TcpClient();
            ModbusIpMaster _master1 = null;
            try
            {

                client1.ReceiveTimeout = 1000;
                client1.SendTimeout = 1000;

                client1.Connect(ip, port);
                _master1 = ModbusIpMaster.CreateIp(client1);
                await _master1.WriteMultipleRegistersAsync(1,address,value);
            }
            catch (InvalidOperationException e)
            {

            }
            finally
            {
                if (_master1 != null)
                {
                    _master1.Dispose();
                }
                _master1.Dispose();
                client1.Dispose();
            }
            return;
        }
    }
}
