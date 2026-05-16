using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.MODEL
{      /**传感器定义   应用定义
           * 1:入口压力   0
           * 2：回压      4
           * 3：围压      3
           * 4：轴压      2
           * 5：出口压力  1
           */
    public class Presure
    {
        public Presure() { }
        public Presure(string name) { }

        public String Name { get; set; }

        public String Description { get; set; }

        public float Value { get; set; }

        public bool IsAlarm { get; set; }

        public DateTime TimeStamp { get; set; }

    }
}
