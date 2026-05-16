using HBHTHPPercolation.BLL;
using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.DAL.FILE;
using HBHTHPPercolation.UI.Helper;
using HBHTHPPercolation.UI.QueryParam;
using NLog;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HBHTHPPercolation.UI
{
    public partial class FormEquizData : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        public FormEquizData()
        {
            InitializeComponent();
            Init();

        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        DataTable table = null;

        int pageNo = 1;

        int pageTotal = 1;

        int pageSize = 20;
        private void Init()
        {
            dateTimePicker1.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);

            dateTimePicker2.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);

            textExportDir.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textUserName.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textHeaderName.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textC1.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textC2.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textD.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textL.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textMiu.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
           textDescription.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textTime.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            table = new DataTable();

            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("入口压力", typeof(float));
            table.Columns.Add("出口压力", typeof(float));

            table.Columns.Add("轴压", typeof(float));
            table.Columns.Add("围压", typeof(float));
            table.Columns.Add("回压", typeof(float));
            table.Columns.Add("瞬时流量", typeof(float));
            table.Columns.Add("渗透率", typeof(float));
            table.Columns.Add("时间", typeof(string));


            dataGridView1.DataSource = table;

            // dataGridView1.AutoResizeColumn(5, DataGridViewAutoSizeColumnMode.AllCells);
            // 基础配置
            dataGridView1.AutoGenerateColumns = false; // 禁止自动生成列
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // 整行选中
            dataGridView1.MultiSelect = true; // 禁止多选（可选）
            dataGridView1.ReadOnly = true; // 禁止用户修改数据（可选）
            dataGridView1.RowTemplate.Height = 80;

            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // 美化样式
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray; // 隔行变色
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 12, FontStyle.Bold); // 表头加粗
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // 列宽自动填满

            // 允许用户调整列宽（默认为 true）
            dataGridView1.AllowUserToResizeColumns = true;

            // 确保列的 Resizable 属性未被禁用
            // dataGridView1.Columns[0].Resizable = DataGridViewTriState.True;
            dataGridView1.Columns[0].Width = 100;
            dataGridView1.Columns[8].Width = 250;
        }

        private DataTable fillData(List<EquizData> datas)
        {
            int id = 0;
            float enterPresure = 0;
            float exitPresure = 0;
            float zhouPresure = 0;
            float weiPresure = 0;
            float backPresure = 0;


            float flowSpeed = 0;
            float k = 0;
            string timestamp = "";

            table.Rows.Clear();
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
                    table.Rows.Add(id, enterPresure, exitPresure, zhouPresure,weiPresure, backPresure, flowSpeed, k, timestamp);

                }
            }
            return table;
        }



        private void queryByCurrPage(object sender, EventArgs e)
        {


        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnFirst_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo = 1;
            logger.Info("pageNo:" + pageNo);
            await dispaly();
        }

        private async void btnUp_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo--;
            if (pageNo < 1)
            {
                pageNo = 1;
            }
            logger.Info("pageNo:" + pageNo);
            await dispaly();
        }

        private async void btnDown_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo++;
            if (pageNo > pageTotal && pageTotal > 0)
            {
                pageNo = pageTotal;
            }

            logger.Info("pageNo:" + pageNo);
            await dispaly();
        }

        private async void btnLast_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo = pageTotal;
            logger.Info("pageNo:" + pageNo);
            await dispaly();
        }

        /**
         * 
         * 导出数据
         * 
         */
        private void button2_Click(object sender, EventArgs e)
        {
            String dir = textExportDir.Text;

            EquizDataHeaderModel model = EquizDataHeaderService.getInstance().queryById(headerId, 0, 20);

            String fileName = FileExport.getInstance().exportEquiz(dir, model);
            MessageBoxHelper.ShowAutoClose("导出成功！" + fileName, "数据导出", 10000);
        }

        /**
         * 根据时间查询数据
         * 
         */
        private async void button1_Click(object sender, EventArgs e)
        {
            pageNo = 1;
            await dispaly();
        }

        public int headerId { set; get; }

        public EquizDataHeaderModel header { set; get; }
        private async Task dispaly()
        {
            long startTime = DateTime.Now.Millisecond;
            EquizDataParam param = prepareParam();
            param.pageNo = pageNo;
            param.pageSize = pageSize;

            logger.Info("pageNo:" + pageNo);
            List<EquizData> datas = EquizDataService.getInstance().query(param);


            EquizDataParam param1 = prepareParam();

            param1.begin = param.begin;
            param1.end = param.end;
            List<EquizData> datas1 = EquizDataService.getInstance().query(param1);



            fillData(datas);


            if (datas1 != null)
            {
                int count = datas1.Count;

                pageTotal = (count / param.pageSize);
                if (pageTotal * param.pageSize < count)
                {
                    pageTotal++;
                }
                if (count == 0)
                {
                    pageTotal = 1;
                }

                labelTotal.Text = "/" + pageTotal;
            }
            else
            {
                labelTotal.Text = "/1";
            }
            if (pageNo < 1)
            {
                pageNo = 1;
            }
            labelPageNo.Text = pageNo + "";

            long endTime = DateTime.Now.Millisecond;
            logger.Info("总时长：" + (endTime - startTime));
        }
        private EquizDataParam prepareParam()
        {
            String beginTime = dateTimePicker1.Text;
            String endTime = dateTimePicker2.Text;

            EquizDataParam param = new EquizDataParam();

            param.pageSize = 20;
            if (beginTime != null && beginTime !="")
            {
                param.begin = DateTime.Parse(beginTime);
            }
            else
            {
                param.begin = DateTime.Now;
            }

            if (endTime != null && endTime != "")
            {
                param.end = DateTime.Parse(endTime);
            }
            else
            {
                param.end = DateTime.Now;
            }

            param.headerId = headerId;
            return param;
        }

        private void textPageNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelTotal_Click(object sender, EventArgs e)
        {

        }

        private async void FormEquizData_Load(object sender, EventArgs e)
        {
            pageNo = 1;
            await dispaly();
            textUserName.Text = header.userName;
            textHeaderName.Text = header.userName;
            textTime .Text = header.updateTime.ToString();
            textC1.Text = header.c1.ToString();

            textC2.Text = header.c2.ToString();
            textMiu.Text = header.miu.ToString();
            textL.Text = header.l.ToString();
            textD.Text = header.d.ToString();
        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textD_TextChanged(object sender, EventArgs e)
        {

        }
    }

}






