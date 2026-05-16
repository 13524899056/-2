using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.MODEL
{
    public class PresureFlowModel
    {
        public List<Presure> presures { get; set; }

        public Flowmeter flowmeter { get; set; }

        public DateTime timestamp {  get; set; }
    }
}
