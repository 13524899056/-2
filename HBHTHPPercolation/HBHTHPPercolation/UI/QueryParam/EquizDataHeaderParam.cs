using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.UI.QueryParam
{
    internal class EquizDataHeaderParam
    {
        public DateTime begin {  get; set; }

        public DateTime end { get; set; }

        public String headerName {  get; set; }

        public String userName {  get; set; }

        public int pageNo {  get; set; }

        public int pageSize { get; set; }

        public int id {  get; set; }
    }
}
