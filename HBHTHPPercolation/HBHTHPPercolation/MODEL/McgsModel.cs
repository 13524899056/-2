using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.MODEL
{
    public class McgsModel
    {
        public int hyb_run { set; get; }
        public int hyb_mode { set; get; }
        public float hyb_press_set { set; get; }

        public float hyb_flow_set { set; get; }
        public float hyb_press_gz { set; get; }

        public float hyb_press_pv { set; get; }
        public float hyb2_press_pv { set; get; }

        public float hyb3_press_pv { set; get; }
        public int hyb_flow_upP { set; get; }

        public int hyb_j1_ml { set; get; }

        public int hyb_j1_l { set; get; }
    }
}
