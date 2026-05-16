using HBHTHPPercolation.DAL.DB;
using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.UI.QueryParam;
using NLog;
using NLog.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;


namespace HBHTHPPercolation.DAL.DB.DAO
{
    internal class EquizDataDao
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private static EquizDataDao instance;

        public static EquizDataDao getInstance()
        {
            if (instance == null)
            {
                instance = new EquizDataDao();
            }
            return instance;
        }
        public int add(EquizData data)
        {
            String sql = "insert into equiz_data(enter_presure , exit_presure,zhou_presure,wei_presure,back_presure,set_flow1,current_flow1,total_flow1,set_flow2,current_flow2,total_flow2,time_stamp,k,header_id)    " +
                "     \r\nvalues(" +
                "@enterPresure," +
                "@exitPresure," +
                "@zhouPresure," +
                "@weiPresure," +
                "@backPresure," +
                "@setFlow1," +
                "@currentFlow1," +
                "@totalFlow1," +
                "@setFlow2," +
                "@currentFlow2," +
                "@totalFlow2," +
                "@CURRENT_TIMESTAMP," +
                "@k," +
                "@headerId);"
                  + " SELECT CAST(SCOPE_IDENTITY() AS INT);";


            Dictionary<String, Object> dict = new Dictionary<String, Object>();
            dict.Add("@enterPresure", data.enterPresure);
            dict.Add("@exitPresure", data.exitPresure);
            dict.Add("@zhouPresure", data.zhouPresure);
            dict.Add("@weiPresure", data.weiPresure);
            dict.Add("@backPresure", data.backPresure);
            dict.Add("@setFlow1", data.setFlow1);
            dict.Add("@currentFlow1", data.curFlow1);
            dict.Add("@totalFlow1", data.totalFlow1);
            dict.Add("@setFlow2", data.setFlow2);
            dict.Add("@currentFlow2", data.curFlow1);
            dict.Add("@totalFlow2", data.curFlow2);

            dict.Add("@CURRENT_TIMESTAMP", data.timestamp);
            dict.Add("@k", data.k);
            dict.Add("@headerId", data.headerId);
            return SqlServerHelper.getInstance().add(sql, dict);
        }

        public List<EquizData> query(EquizDataParam param)
        {
            String sql = "SELECT   id\r\n      ," +
                "enter_presure as enterPresure\r\n      ," +
                "exit_presure as exitPresure\r\n      ," +
                "zhou_presure as zhouPresure\r\n      ," +
                "wei_presure as weiPresure\r\n      ," +
                "back_presure as backPresure\r\n      ," +
                "set_flow1 as setFlow1\r\n      ," +
                "current_flow1 as curFlow1\r\n      ," +
                "total_flow1 as totalFlow1\r\n      ," +
                "set_flow2 as setFlow2\r\n      ," +
                "current_flow2 as curFlow2\r\n      ," +
                "total_flow2 as totalFlow2\r\n      ," +
                "time_stamp as timestamp\r\n ,k,RowNum " +
                "FROM    (\r\n    SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS RowNum \r\n    FROM equiz_Data\r\n) AS TempTable" +
                " where  1=1 ";
            if (param.begin != null && param.headerId < 0)
            {
                sql +="  and time_stamp >= '" + param.begin.ToString("yyyy-MM-dd HH:mm:ss.sss")+"'";
            }

            if (param.end != null && param.headerId < 0)
            {
                sql += "  and time_stamp <= '" + param.end.ToString("yyyy-MM-dd HH:mm:ss.sss")+"'";
            }

            if (param.pageNo >0 && param.pageSize > 0)
            {
                sql += " and  RowNum between "+ (( param.pageNo -1) * param.pageSize +1) + " and " + " " + param.pageNo * param.pageSize ;
            }

            if (param.headerId >0)
            {
                sql += "  and header_id = " + param.headerId + " ";
            }
            logger.Info(sql);
            return  SqlServerHelper.getInstance().query<EquizData>(sql); ;
        }

      
    }
}
