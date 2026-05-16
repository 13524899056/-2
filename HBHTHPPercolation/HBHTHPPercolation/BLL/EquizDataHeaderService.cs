using HBHTHPPercolation.DAL.DB.DAO;
using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.UI.QueryParam;
using NLog;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HBHTHPPercolation.BLL
{
    internal class EquizDataHeaderService
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        private static EquizDataHeaderService headerService;

        public static EquizDataHeaderService getInstance()
        {
            if (headerService == null)
            {
                headerService = new EquizDataHeaderService();
            }
            return headerService;
        }

        private EquizDataHeaderService() { }

        public int add(EquizDataHeaderModel header)
        {
            logger.Info(@"新增实验数据userName={userName}, headerName={headerName},c1={c1},l={l},d={d},frequence={frequence},miu={miu},description={description}",
                header.userName, header.headerName, header.c1, header.c2, header.l, header.d, header.frequence, header.miu,header.description);
            int id = EquizDataHeaderDao.getInstance().add(header);
            logger.Info(@"新增实验数据成功id={id}", id);
            return id;

        }

        public int update(EquizDataHeaderModel header)
        {
            int count = EquizDataHeaderDao.getInstance().update(header);
            logger.Info(@"更新实验数据成功count={count}", count);
            return count;
        }

        public int delete(EquizDataHeaderModel header)
        {
            logger.Info(@"删除实验数据id={id}", header.id);
            return EquizDataHeaderDao.getInstance().delete(header);
        }

        public List<EquizDataHeaderModel> queryList(EquizDataHeaderParam param)
        {
            logger.Info(@"查询实验数据headerName={headerName},
            userName={userName},bengin={begin},
            end={end},pageNo={pageNo},pageSize={pageSize}",
            param.headerName, param.userName, param.begin,
            param.end, param.pageNo, param.pageSize);

            return EquizDataHeaderDao.getInstance().queryList(param);
        }

        public EquizDataHeaderModel   queryById(int id, int pageNo, int pageSize = 20)
        {
            //查询实验数据
            EquizDataHeaderParam param = new EquizDataHeaderParam();
            param.id = id;
           
            EquizDataHeaderModel model = EquizDataHeaderDao.getInstance().queryById(param);

            if (model == null)
            {
                return null;
            }
            //2组装测试数据

            EquizDataParam p = new EquizDataParam();
            p.headerId = id;
            p.pageNo = pageNo;
            p.pageSize = pageSize;
            List<EquizData> details = EquizDataDao.getInstance().query(p);
            if (model != null)
            {
                model.equizDatas = details;
            }

            return model;
        }
    }
}
