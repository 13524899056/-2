using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL.DB.MODEL
{
    public class EquizData
    {
        public EquizData() { }
        public int id { set; get; }

        public int headerId { set; get; }
        public float enterPresure { set; get; }

        public float exitPresure { set; get; }

        public float zhouPresure { set; get; }


        public float weiPresure { set; get; }

        public float backPresure { set; get; }

        public float setFlow1 { set; get; }

        public float setFlow2 { set; get; }

        public float curFlow1 { set; get; }

        public float curFlow2 { set; get; }

        public float totalFlow1 { set; get; }

        public float totalFlow2 { set; get; }

        public float k { set; get; }
        public DateTime timestamp { set; get; }
    }
}
