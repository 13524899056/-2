using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL.DB.MODEL
{
    public class EquizDataHeaderModel
    {
        public EquizDataHeaderModel() { }

        public int id { get; set; }

        public string userName { get; set; }

        public String headerName { get; set; }

        public String description { get; set; }

        public float d { get; set; }

        public float l { get; set; }

        public float miu { get; set; }

        public float c1 { get; set; }

        public float c2 { get; set; }

        public int frequence { get; set; }

        public int isDelete { get; set; }

        public DateTime createTime { get; set; }

        public DateTime updateTime { get; set; }

        public List<EquizData> equizDatas { get; set; }

        public int pageNo {  get; set; }

        public int count {  get; set; }
    }
}
