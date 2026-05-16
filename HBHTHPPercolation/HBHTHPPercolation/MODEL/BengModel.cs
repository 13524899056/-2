using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.MODEL
{
    internal class BengModel
    {

        public BengModel() { }

        public float bengACurrentPresure {  get; set; }

        public float bengBCurrentPresure { get; set; }

        public float bengAFlow {  get; set; }

        public bool bengAStatus {  get; set; }

        public bool bengBStatus { get;  set; }

        public bool btnAPai {  get; set; }

        public bool btnBPai { get; set; }

        public bool btnAXi { get; set; }

        public bool btnBXi { get;set; }

        public bool btnStartStop { get; set; }

        private ushort runMode {  get; set; }

        public void ConvertToProperty(ushort[] datas)
        {
            bengACurrentPresure = datas[0];

        }
    }
}
