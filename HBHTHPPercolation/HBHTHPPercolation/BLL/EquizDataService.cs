using HBHTHPPercolation.DAL.DB.DAO;
using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.UI.QueryParam;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.BLL
{
    /**
     * 
     * 测试数据服务类
     */
    internal class EquizDataService

    {

        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        //测试数据dao
       

        //测试数据数据
        private static EquizDataService instance;
        private EquizDataService()
        {
            
        }
        public static EquizDataService getInstance()
        {
            if (instance == null)
            {
                instance = new EquizDataService();
            }
            return instance;
        }


        public int add(EquizData data)
        {
            int id= EquizDataDao.getInstance().add(data);
            logger.Info("新增测试数据成功! id = " + id);
            return id;
        }

        public List<EquizData> query(EquizDataParam param)
        {
            return EquizDataDao.getInstance().query(param);

        }

        public  int Count(EquizDataParam param)
        {
            List<EquizData> datas = EquizDataDao.getInstance().query(param);
            if (datas != null)
            {
                return datas.Count;
            }else
            {
                return 0;
            }

        }
    }
}
