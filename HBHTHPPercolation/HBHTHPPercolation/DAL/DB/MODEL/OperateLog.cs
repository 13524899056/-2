using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL.DB.MODEL
{
    internal class OperateLog
    {
        public OperateLog() { }
    
        public int id {  get; set; }

        public string operateName {  get; set; }

        public float oldValue {  get; set; }

        public float newValue { get; set; }

        public DateTime timestamp {  get; set; }
    }
}
