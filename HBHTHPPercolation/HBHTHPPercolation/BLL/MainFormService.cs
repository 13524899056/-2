using HBHTHPPercolation.DAL;
using HBHTHPPercolation.MODEL;
using HBHTHPPercolation.TOOL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using System.Drawing.Text;
namespace HBHTHPPercolation.BLL
{
    internal class MainFormService
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private static MainFormService mainFormService;

        private static ModbusRtu rtu = new ModbusRtu();
        public static MainFormService getInstance()
        {
            if (mainFormService == null)
            {
                rtu.Connect(9600);
                mainFormService = new MainFormService();

            }
            return mainFormService;
        }

        public async Task<List<Presure>> readPresures()
        {
            List<Presure> list = new List<Presure>();
            ushort[] results = await dealPresure1(1, 128, 5);

            return buildPresures(results);

        }

        private List<Presure> buildPresures(ushort[] results)
        {
            List<Presure> list = new List<Presure>();


            Presure presure = null;
            List<Presure> list1 = new List<Presure>();
            if (results != null && results.Length == 5)
            {
                for (int i = 0; i < 5; i++)
                {
                    
                    presure = new Presure();
                    presure.Value = Convert.ToSingle(results[i]) * 0.1f;
                    if (results[i] == 65535)
                    {
                        presure.Value = -0.1f;
                    }
                    list.Add(presure);
                }
                /**传感器定义   应用定义
           * 1:入口压力   0     入口 
           * 2：回压      4     轴压
           * 3：围压      3     围压
           * 4：轴压      2     出口
           * 5：出口压力  1    回压
           */
                
                list1.Add(list[0]);//入口 
                list1.Add(list[3]);//轴压
                list1.Add(list[2]);//围压
               
                list1.Add(list[4]);//出口
                list1.Add(list[1]);//回压  



            }

          
            return list1;
        }

        /**
         * 读真实压力
         */
        private async Task<ushort[]> dealPresure1(byte slaveId, ushort startAddress, ushort numberOfPoints)
        {
            logger.Info($"读取压力:slaveId:{slaveId}  startAddress:{startAddress}  numberOfPoints:{numberOfPoints}");

            List<Presure> list = new List<Presure>();
            ushort[] results = await rtu.ReadRegisters(slaveId, startAddress, numberOfPoints);
            logger.Info("读取压力结果slaveId:" + slaveId + results != null ? "" : "result is null");
            if (results != null && results.Length > 0)
            {
                foreach (ushort r in results)
                {
                    logger.Info("" + r);
                }
            }
            return results;

        }

        /**
         * 测试用
         */
        public Task<List<Presure>> dealPresure(byte slaveId, ushort startAddress, ushort numberOfPoints)
        {
            logger.Info($"读取压力:slaveId:{slaveId}  startAddress:{startAddress}  numberOfPoints:{numberOfPoints}");
            return Task.Run(() =>
            {
                List<Presure> list = new List<Presure>();
                /*  ushort[] results = rtu.ReadRegisters(slaveId, startAddress, numberOfPoints);
                  if (results == null)
                  {

                  }*/
                list = test();
                return list;
            });
        }


        /**
         * 读取流量计流速和累积流量
         */
        public async Task<Flowmeter> readFlowmeter(byte slaveId)
        {
            // slaveId = 1;
            ushort startAddress = 16;
            ushort numberOfPoints = 2;
            Flowmeter flowmeter = new Flowmeter();
            //读取流速 slaveId = startAddress=16 numberOfPoints=2
            var task1 = readFlowmeter(slaveId, startAddress, numberOfPoints);
            //读取流量累积slaveId = startAddress=26 numberOfPoints=2
            startAddress = 26;
            numberOfPoints = 2;
            var task2 = readFlowmeter(slaveId, startAddress, numberOfPoints);

            await Task.WhenAll(task1, task2);
            flowmeter.Speed = task1.Result;
            flowmeter.Total = task2.Result;
            flowmeter.TimeStamp = new DateTime();

            return flowmeter;

        }
        public async Task<float> readFlowmeter(byte slaveId, ushort startAddress, ushort numberOfPoints)
        {
            logger.Info($"读取流量计:slaveId:{slaveId}  startAddress:{startAddress}  numberOfPoints:{numberOfPoints}");

            Flowmeter flowmeter = new Flowmeter();

            ushort[] results = await rtu.ReadRegistersAsync(slaveId, startAddress, numberOfPoints);
            if (results == null)
            {
                logger.Info("未能读取流量计数据：");
                return 0f;
            }
            logger.Info("读取流量计结果数据+" + slaveId + "：result0:" + results[0] + "  result1:" + results[1]);

            return ModbusConvert.ConvertToFloat(results[1], results[0]);

        }

        /**
         * 重置累积流量
         */
        public async Task ResetTotalFlowmeter(byte slaveId)
        {
            Flowmeter flowmeter = new Flowmeter();
            //重置累积流量
            await writeFlowmeter(slaveId, 26);
        }

        public Task WriteFlowmeter(byte slaveId, ushort startAddress, ushort value)
        {
            return Task.Run(() =>
            {
                Flowmeter flowmeter = new Flowmeter();
                rtu.WriteRegister(slaveId, startAddress, value);

            });
        }

        public Task writeFlowmeter(byte slaveId, ushort startAddress)
        {
            return Task.Run(() =>
            {
                Flowmeter flowmeter = new Flowmeter();
                rtu.WriteRegister(slaveId, startAddress, 0);

            });
        }


        private List<Presure> test()
        {
            List<Presure> list = new List<Presure>();
            Random random = new Random();
            Presure p = new Presure();
            p.Value = (float)random.NextDouble() * 100;
            list.Add(p);
            p = new Presure();
            p.Value = (float)random.NextDouble() * 100;
            list.Add(p);
            p = new Presure();
            p.Value = (float)random.NextDouble() * 100;
            list.Add(p);
            p = new Presure();
            p.Value = (float)random.NextDouble() * 100;
            list.Add(p);
            p = new Presure();
            p.Value = (float)random.NextDouble() * 100;
            list.Add(p);
            return list;
        }
        public void dealFlow()
        {

        }

    }
}
