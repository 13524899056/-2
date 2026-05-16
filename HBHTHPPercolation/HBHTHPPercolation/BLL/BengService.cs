using HBHTHPPercolation.DAL;
using HBHTHPPercolation.MODEL;
using HBHTHPPercolation.TOOL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.BLL
{
    internal class BengService
    {
        private static BengService instance;

        private byte slaveId = 1;

        private ushort startAddress = 0;

        private ushort number = 30;

        private BengService() { }

        public static BengService getInstance()
        {
            if (instance == null)
            {
                instance = new BengService();
            }
            return instance;
        }

        public async Task Write(ushort address, ushort value)
        {
            await ModbusTcpHelper.getInstance().WriteSingle(address, value);
        }

        public async Task WriteMulti (ushort address, ushort[] value)
        {
            await ModbusTcpHelper.getInstance().WriteMultiple(address,value);
        }



        public async Task<McgsModel> readFromMcgs()
        {
            McgsModel model = new McgsModel();
            ushort[] tempData =  await readMcgs();
            model.hyb_run = tempData[0];
            model.hyb_mode = tempData[1];
            model.hyb_press_set = ModbusConvert.ConvertToFloat(tempData[2], tempData[3]);

            model.hyb_flow_set = ModbusConvert.ConvertToFloat(tempData[4], tempData[5]);
            model.hyb_press_gz = ModbusConvert.ConvertToFloat(tempData[6], tempData[7]);

            model.hyb_press_pv = ModbusConvert.ConvertToFloat(tempData[8], tempData[9]);
            model.hyb2_press_pv = ModbusConvert.ConvertToFloat(tempData[10], tempData[11]);

            model.hyb3_press_pv = ModbusConvert.ConvertToFloat(tempData[12], tempData[13]);
            model.hyb_flow_upP = tempData[14];

            model.hyb_j1_ml = tempData[15];

            model.hyb_j1_l = tempData[16];

            Console.WriteLine($"hyb_run:{model.hyb_run}");
            Console.WriteLine($"hyb_mode:{model.hyb_mode}");

            Console.WriteLine($"hyb_press_set:{model.hyb_press_set}");
            Console.WriteLine($"hyb_flow_set:{model.hyb_flow_set}");
            Console.WriteLine($"hyb_press_gz:{model.hyb_press_gz}");
            Console.WriteLine($"hyb_press_pv:{model.hyb_press_pv}");
            Console.WriteLine($"hyb2_press_pv:{model.hyb2_press_pv}");
            Console.WriteLine($"hyb3_press_pv:{model.hyb3_press_pv}");
            Console.WriteLine($"hyb_flow_upP:{model.hyb_flow_upP}");
            Console.WriteLine($"hyb_j1_ml:{model.hyb_j1_ml}");
            Console.WriteLine($"hyb_j1_l:{model.hyb_j1_l}");
            return model;
        }

        private async Task<ushort[]> readMcgs()
        {
            ushort[] datas = await  ModbusTcpHelper.getInstance().ReadMultiAsync(1, 18, 17);

            return datas;
        }
    }
}
