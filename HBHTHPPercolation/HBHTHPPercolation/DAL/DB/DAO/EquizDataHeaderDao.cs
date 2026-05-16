using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.UI.QueryParam;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.DAL.DB.DAO
{
    internal class EquizDataHeaderDao
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private static EquizDataHeaderDao instance;
        public static EquizDataHeaderDao getInstance()
        {
            if (instance == null)
            {
                instance = new EquizDataHeaderDao();
            }
            return instance;

        }

        private EquizDataHeaderDao() { }


        public int add(EquizDataHeaderModel model)
        {
            String sql = "insert into equiz_data_header \r\n(user_name,header_name,d,l," +
                "miu,c1,c2,frequence,is_delete,create_time,update_time,description)\r\n" +
                "values(@userName," +
                "@headerName," +
                "@d," +
                "@l," +
                "@miu," +
                "@c1," +
                "@c2," +
                "@frequence," +
                "@is_delete," +
                "@createTime," +
                "@updateTime," +
                "@description);"
                 + " SELECT CAST(SCOPE_IDENTITY() AS INT);";

            DateTime d = DateTime.Now;
            Dictionary<String, Object> dict = new Dictionary<String, Object>();
            dict.Add("@userName", model.userName);
            dict.Add("@headerName", model.headerName);
            dict.Add("@d", model.d);
            dict.Add("@l", model.l);
            dict.Add("@miu", model.miu);
            dict.Add("@c1", model.c1);
            dict.Add("@c2", model.c2);
            dict.Add("@frequence", model.frequence);
            dict.Add("@is_delete", 0);
            dict.Add("@createTime", d);
            dict.Add("@updateTime", d);
            dict.Add("@description", model.description);

            return SqlServerHelper.getInstance().add(sql, dict);

        }

        public int update(EquizDataHeaderModel model)
        {

            String sql = "update equiz_data_header set update_time =  @datetime where id = @id";

            Dictionary<String, Object> dict = new Dictionary<String, Object>();
            dict.Add("@datetime",DateTime.Now);
            dict.Add("@id", model.id);
            return SqlServerHelper.getInstance().update(sql, dict);
        }

        public int delete(EquizDataHeaderModel model)
        {
            String sql = "update equiz_data_header set is_delete = 1 where id = " + model.id;

            Dictionary<String, Object> dict = new Dictionary<String, Object>();
            return SqlServerHelper.getInstance().update(sql, dict);
        }

        public int count(EquizDataHeaderParam param) { return 0; }

        public EquizDataHeaderModel queryById(EquizDataHeaderParam param)
        {

            List<EquizDataHeaderModel> headers = queryList(param);
            if (headers != null && headers.Count == 1)
            {
                return headers[0];
            }
            return null;

        }

        public List<EquizDataHeaderModel> queryList(EquizDataHeaderParam param)
        {

            String sql = "select \r\nid ," +
                "\r\nuser_name as userName,\r\n" +
                "header_name as headerName," +
                "\r\nd,\r\nl,\r\nmiu,\r\n" +
                "frequence,\r\n" +
                "is_delete as isDelete,\r\n" +
                "create_time as createTime,\r\n" +
                "update_time as updateTime,\r\n" +
                "description,RowNum \r\n" +
                "from  (SELECT *, ROW_NUMBER() OVER (ORDER BY Id) AS RowNum  from equiz_data_header) as TempTable where is_delete=0 ";
            if (param.begin != null && param.id < 1)
            {
                sql += "  and create_time >= '" + param.begin.ToString("yyyy-MM-dd HH:mm:ss.sss") + "'";
            }

            if (param.end != null && param.id < 1)
            {
                sql += "  and create_time <= '" + param.end.ToString("yyyy-MM-dd HH:mm:ss.sss") + "'";
            }

            if (param.userName != null && param.userName != "" && param.id < 1)
            {
                sql += "  and user_name = '" + param.userName + "' ";
            }
            if (param.headerName != null && param.headerName != "" && param.id < 1)
            {
                sql += "  and header_name = '" + param.headerName + "' ";
            }
            if (param.pageNo > 0 && param.pageSize > 0)
            {
                sql += " and  RowNum between " + ((param.pageNo - 1) * param.pageSize + 1) + " and " + " " + param.pageNo * param.pageSize;
            }

            if (param.id > 0 )
            {
                sql += " and  id = " +param.id;
            }
            logger.Info(sql);

            return SqlServerHelper.getInstance().query<EquizDataHeaderModel>(sql);

        }
    }
}
