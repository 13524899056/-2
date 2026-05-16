using HBHTHPPercolation.DAL.DB.MODEL;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Documents;


namespace HBHTHPPercolation.DAL.FILE
{
    internal class FileExport
    {

        private static FileExport instance;

        public static FileExport getInstance()
        {
            if (instance == null)
            {
                instance = new FileExport();
            }
            return instance;
        }
        public String export(string dir, List<EquizData> datas)
        {

            // 1. 创建数据
            DataTable dt = new DataTable();


            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("入口压力", typeof(float));
            dt.Columns.Add("出口压力", typeof(float));
            dt.Columns.Add("瞬时流量", typeof(float));
            dt.Columns.Add("渗透率", typeof(float));
            dt.Columns.Add("时间", typeof(string));

            int id = 0;
            float enterPresure = 0;
            float exitPresure = 0;
            float flowSpeed = 0;
            float k = 0;
            string timestamp = "";

            dt.Rows.Clear();
            if (datas != null && datas.Count > 0)
            {

                foreach (EquizData data in datas)
                {
                    id = data.id;
                    enterPresure = data.enterPresure;
                    exitPresure = data.exitPresure;
                    flowSpeed = data.curFlow1;

                    k = data.k;
                    timestamp = data.timestamp.ToString("yyyy-MM-dd HH:MM:ss sss");
                    dt.Rows.Add(id, enterPresure, exitPresure, flowSpeed, k, timestamp);

                }

            }


            // 2. 创建工作簿
            IWorkbook workbook = new XSSFWorkbook();

            ICellStyle centerStyle = workbook.CreateCellStyle();
            centerStyle.Alignment = HorizontalAlignment.Center;    // 水平居中
            centerStyle.VerticalAlignment = VerticalAlignment.Center; // 垂直居中

            ISheet sheet = workbook.CreateSheet("渗透率实验数据");
            //锁定第一行标题行
            sheet.CreateFreezePane(0, 1, 0, 1);


            sheet.SetColumnWidth(1, 20 * 256);
            sheet.SetColumnWidth(2, 20 * 256);

            sheet.SetColumnWidth(3, 20 * 256);
            sheet.SetColumnWidth(4, 20 * 256);
            sheet.SetColumnWidth(5, 50 * 256);

            // 3. 写入表头
            IRow headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("ID");
            headerRow.CreateCell(1).SetCellValue("入口压力");
            headerRow.CreateCell(2).SetCellValue("出口压力");
            headerRow.CreateCell(3).SetCellValue("瞬时流量");
            headerRow.CreateCell(4).SetCellValue("渗透率");
            headerRow.CreateCell(5).SetCellValue("时间");

            // 4. 写入数据
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                IRow row = sheet.CreateRow(i + 1);
                row.CreateCell(0).SetCellValue(dt.Rows[i]["ID"].ToString());
                row.CreateCell(1).SetCellValue(dt.Rows[i]["入口压力"].ToString());
                row.CreateCell(2).SetCellValue(dt.Rows[i]["出口压力"].ToString());
                row.CreateCell(3).SetCellValue(dt.Rows[i]["瞬时流量"].ToString());
                row.CreateCell(4).SetCellValue(dt.Rows[i]["渗透率"].ToString());
                row.CreateCell(5).SetCellValue(dt.Rows[i]["时间"].ToString());

            }

            // 5. 保存到文件
            string fileName = dir + "\\data_" + DateTime.Now.ToString("yyyy-MM-dd_HHmmss") + ".xlsx";
            using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
            return fileName;

        }

        public String exportEquiz(string dir, EquizDataHeaderModel model)
        {

            // 1. 创建数据
            DataTable dt = new DataTable();


            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("入口压力", typeof(float));
            dt.Columns.Add("出口压力", typeof(float));
            dt.Columns.Add("轴压", typeof(float));
            dt.Columns.Add("围压", typeof(float));
            dt.Columns.Add("回压", typeof(float));
            dt.Columns.Add("瞬时流量", typeof(float));
            dt.Columns.Add("渗透率", typeof(float));
            dt.Columns.Add("时间", typeof(string));

            int id = 0;
            float enterPresure = 0;
            float exitPresure = 0;
            float zhouPresure = 0;
            float weiPresure = 0;
            float backPresure = 0;
            float flowSpeed = 0;
            float k = 0;
            string timestamp = "";
            List<EquizData> datas = model.equizDatas;

            dt.Rows.Clear();
            if (datas != null && datas.Count > 0)
            {

                foreach (EquizData data in datas)
                {
                    id = data.id;
                    enterPresure = data.enterPresure;
                    exitPresure = data.exitPresure;
                    zhouPresure = data.zhouPresure;
                    weiPresure = data.weiPresure;
                    backPresure = data.backPresure;
                    flowSpeed = data.curFlow1;

                    k = data.k;
                    timestamp = data.timestamp.ToString("yyyy-MM-dd HH:MM:ss sss");
                    dt.Rows.Add(id, enterPresure, exitPresure,zhouPresure,weiPresure,backPresure, flowSpeed, k, timestamp);

                }

            }


            // 2. 创建工作簿
            IWorkbook workbook = new XSSFWorkbook();

            ICellStyle centerStyle = workbook.CreateCellStyle();
            centerStyle.Alignment = HorizontalAlignment.Center;    // 水平居中
            centerStyle.VerticalAlignment = VerticalAlignment.Center; // 垂直居中

            ISheet sheet = workbook.CreateSheet("渗透率实验数据");
            //锁定第一行标题行
            sheet.CreateFreezePane(0, 1, 0, 1);


            sheet.SetColumnWidth(1, 20 * 256);
            sheet.SetColumnWidth(2, 20 * 256);

            sheet.SetColumnWidth(3, 20 * 256);
            sheet.SetColumnWidth(4, 20 * 256);
            sheet.SetColumnWidth(5, 50 * 256);

            // 3. 写入表头


            IRow headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("实验人");
            headerRow.CreateCell(1).SetCellValue(model.userName);
            headerRow.CreateCell(2).SetCellValue("实验主题");
            headerRow.CreateCell(3).SetCellValue(model.headerName);
            headerRow.CreateCell(4).SetCellValue("描述");
            headerRow.CreateCell(5).SetCellValue(model.description);
            IRow headerRow1 = sheet.CreateRow(1);
            headerRow1.CreateCell(0).SetCellValue("直径D");
            headerRow1.CreateCell(1).SetCellValue(model.d);
            headerRow1.CreateCell(2).SetCellValue("长度L");
            headerRow1.CreateCell(3).SetCellValue(model.l);
            headerRow1.CreateCell(4).SetCellValue("C1");
            headerRow1.CreateCell(5).SetCellValue(model.c1);
            IRow headerRow2 = sheet.CreateRow(2);
            headerRow2.CreateCell(0).SetCellValue("C2");
            headerRow2.CreateCell(1).SetCellValue(model.c2);
            headerRow2.CreateCell(2).SetCellValue("粘度μ");
            headerRow2.CreateCell(3).SetCellValue(model.miu);
            headerRow2.CreateCell(4).SetCellValue("实验时间");

            headerRow2.CreateCell(1).SetCellValue(model.updateTime.ToString());

            IRow headerRow3 = sheet.CreateRow(3);
            headerRow3.CreateCell(0).SetCellValue("ID");
            headerRow3.CreateCell(1).SetCellValue("入口压力");
            headerRow3.CreateCell(2).SetCellValue("出口压力");
            headerRow3.CreateCell(3).SetCellValue("轴压");
            headerRow3.CreateCell(4).SetCellValue("围压");
            headerRow3.CreateCell(5).SetCellValue("回压");
            headerRow3.CreateCell(6).SetCellValue("瞬时流量");
            headerRow3.CreateCell(7).SetCellValue("渗透率");
            headerRow3.CreateCell(8).SetCellValue("时间");

            // 4. 写入数据
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                IRow row = sheet.CreateRow(i + 4);
                row.CreateCell(0).SetCellValue(dt.Rows[i]["ID"].ToString());
                row.CreateCell(1).SetCellValue(dt.Rows[i]["入口压力"].ToString());
                row.CreateCell(2).SetCellValue(dt.Rows[i]["出口压力"].ToString());
                row.CreateCell(3).SetCellValue(dt.Rows[i]["轴压"].ToString());
                row.CreateCell(4).SetCellValue(dt.Rows[i]["围压"].ToString());
                row.CreateCell(5).SetCellValue(dt.Rows[i]["回压"].ToString());
                row.CreateCell(6).SetCellValue(dt.Rows[i]["瞬时流量"].ToString());
                row.CreateCell(7).SetCellValue(dt.Rows[i]["渗透率"].ToString());
                row.CreateCell(8).SetCellValue(dt.Rows[i]["时间"].ToString());

            }

            String userName = model.userName == null ? "" : model.userName.Trim();
            String headerName = model.headerName == null ? "" : model.headerName.Trim();

            // 5. 保存到文件
            string fileName = dir + "\\" + userName + "_" + headerName + "_"+ DateTime.Now.ToString("yyyy - MM - dd_HHmmss") + ".xlsx";
            using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fs);
            }
            return fileName;

        }
    }
}
