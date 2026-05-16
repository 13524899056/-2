using HBHTHPPercolation.BLL;
using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.DAL.FILE;
using HBHTHPPercolation.UI.Helper;
using HBHTHPPercolation.UI.QueryParam;
using NLog;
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
    public partial class FormEquizHeader : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();
        public FormEquizHeader()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            init();
        }

        DataTable table = null;

        int pageSize = 20;

        int pageTotal = 1;

        int pageNo = 1;



        private void init()
        {
            dateTimePicker1.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);

            dateTimePicker2.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);

            textExportDir.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textUserName.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);
            textHeaderName.Font = new Font("Microsoft YaHei", 20, FontStyle.Regular);

            table = new DataTable();

            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("实验人", typeof(string));
            table.Columns.Add("实验主题", typeof(string));
            table.Columns.Add("实验描述", typeof(string));
            table.Columns.Add("实验时间", typeof(string));
           
            dataGridView1.DataSource = table;

            // 创建按钮列
            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
            btnColumn.Name = "btnQueryAction";           // 列的唯一标识名
            btnColumn.HeaderText = "";          // 列的标题文本
            btnColumn.Text = "查看";                // 按钮上显示的文本
            btnColumn.Width = 100;
            btnColumn.UseColumnTextForButtonValue = true; // 让整列按钮都显示上面设置的Text文本
            dataGridView1.Columns.Add(btnColumn);


            // 创建按钮列
            DataGridViewButtonColumn btnColumn1 = new DataGridViewButtonColumn();
            btnColumn1.Name = "btnExportAction";           // 列的唯一标识名
            btnColumn1.HeaderText = "";          // 列的标题文本
            btnColumn1.Text = "导出";
            btnColumn1.Width = 100;// 按钮上显示的文本
            btnColumn1.UseColumnTextForButtonValue = true; // 让整列按钮都显示上面设置的Text文本

            // 将按钮列添加到 DataGridView 中
            dataGridView1.Columns.Add(btnColumn1);

            // 创建按钮列
            DataGridViewButtonColumn btnColumnDelete = new DataGridViewButtonColumn();
            btnColumnDelete.Name = "btnDeleteAction";           // 列的唯一标识名
            btnColumnDelete.HeaderText = "";          // 列的标题文本
            btnColumnDelete.Text = "删除";
            btnColumnDelete.Width = 100;// 按钮上显示的文本
            btnColumnDelete.UseColumnTextForButtonValue = true; // 让整列按钮都显示上面设置的Text文本

            // 将按钮列添加到 DataGridView 中
            //dataGridView1.Columns.Add(btnColumnDelete);


            // 基础配置
            dataGridView1.AutoGenerateColumns = false; // 禁止自动生成列
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // 整行选中
            dataGridView1.MultiSelect = true; // 禁止多选（可选）
            dataGridView1.ReadOnly = true; // 禁止用户修改数据（可选）
            dataGridView1.RowTemplate.Height = 80;

            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // 设置为自动调整，表头高度会根据字体和内容自动变化
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            // 美化样式
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray; // 隔行变色
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 16, FontStyle.Bold); // 表头加粗
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // 列宽自动填满
                                                                                      // 设置所有数据单元格的默认字体
            dataGridView1.DefaultCellStyle.Font = new Font("宋体", 11);
            // 允许用户调整列宽（默认为 true）
            dataGridView1.AllowUserToResizeColumns = true;

            // 确保列的 Resizable 属性未被禁用
            // dataGridView1.Columns[0].Resizable = DataGridViewTriState.True;
            dataGridView1.Columns[0].Width = 80;
            dataGridView1.Columns[1].Width = 140;
            dataGridView1.Columns[2].Width = 140;
            dataGridView1.Columns[3].Width = 140;
            dataGridView1.Columns[4].Width = 160;
            dataGridView1.Columns[5].Width = 80;
            dataGridView1.Columns[6].Width = 80;
            //dataGridView1.Columns[7].Width = 80;
        }
        /**
         * 查询实验数据
         * 1.根据条件查询实验记录，当前页，总页数
         * 2.页面展示实验记录
         * 
         */
        private void btnQuery_Click(object sender, EventArgs e)
        {
            pageNo = 1;
            display();
        }


        private void display()
        {
            //查询实验记录
            EquizDataHeaderParam param = prepareParam();

            List<EquizDataHeaderModel> headers = EquizDataHeaderService.getInstance().queryList(param);
            int tempPageNo = param.pageNo;
            param.pageNo = 0;
            List<EquizDataHeaderModel> headerTotal = EquizDataHeaderService.getInstance().queryList(param);
            param.pageNo = tempPageNo;

            //展示

            fillData(headers);

            if (headerTotal != null)
            {
                int count = headerTotal.Count;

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
        }
        private EquizDataHeaderParam prepareParam()
        {
            EquizDataHeaderParam param = new EquizDataHeaderParam();
            param.pageNo = pageNo;
            param.pageSize = pageSize;

            param.userName = textUserName.Text;
            param.headerName = textHeaderName.Text;

            String strBegin = dateTimePicker1.Text;
            String strEnd = dateTimePicker2.Text;
            if (strBegin == "")
            {
                param.begin = DateTime.Now;
            }
            else
            {
                param.begin = DateTime.Parse(strBegin);
            }
            if (strEnd == "")
            {
                param.end = DateTime.Now;
            }
            else
            {
                param.end = DateTime.Parse(strEnd);
            }
            return param;
        }

        private void fillData(List<EquizDataHeaderModel> datas)
        {
            int id = 0;
            String userName = "";
            String headerName = "";
            String description = "";
            string timestamp = "";

            table.Rows.Clear();
            if (datas != null && datas.Count > 0)
            {

                foreach (EquizDataHeaderModel data in datas)
                {
                    id = data.id;
                    userName = data.userName;
                    headerName = data.headerName;
                    description = data.description;

                    
                    timestamp = data.updateTime.ToString("yyyy-MM-dd HH:MM:ss sss");
                    table.Rows.Add(id, userName, headerName, description, timestamp);

                }
            }
           
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 确保点击的是有效行（表头行的 RowIndex 为 -1），且点击的是我们指定的按钮列
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "btnQueryAction")
            {
                // 获取当前行的数据，例如获取第一列（姓名）的值
                string name = dataGridView1.Rows[e.RowIndex].Cells["id"].Value.ToString();
                //MessageBox.Show($"你点击了 {name} 所在行的按钮！");

                // 在这里可以编写你的业务逻辑，比如弹出修改窗口、删除当前行等
            }
        }

        private void CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 确保点击的是有效行（表头行的 RowIndex 为 -1），且点击的是我们指定的按钮列
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "btnQueryAction")
            {
                // 获取当前行的数据，例如获取第一列（姓名）的值
                string name = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                //MessageBox.Show($"你点击了 {name} 所在行的按钮！");
                showDetail(Convert.ToInt32(name));
                // 在这里可以编写你的业务逻辑，比如弹出修改窗口、删除当前行等
            }
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "btnExportAction")
            {
                // 获取当前行的数据，例如获取第一列（姓名）的值
                string name = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
               // MessageBox.Show($"你点击了 {name} 所在行的按钮！");
               String fileName =  export(Convert.ToInt32(name));
                // 在这里可以编写你的业务逻辑，比如弹出修改窗口、删除当前行等
                MessageBoxHelper.ShowAutoClose("导出成功！" + fileName, "数据导出", 10000);
            }
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].Name == "btnDeleteAction")
            {
                // 获取当前行的数据，例如获取第一列（姓名）的值
                string name = dataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                // MessageBox.Show($"你点击了 {name} 所在行的按钮！");
                int count = delete(Convert.ToInt32(name));
                // 在这里可以编写你的业务逻辑，比如弹出修改窗口、删除当前行等
                MessageBoxHelper.ShowAutoClose("删除成功！" + count, "删除", 10000);

                logger.Info("pageTotal:" + pageTotal);
                
                if (pageNo > pageTotal && pageTotal > 0)
                {
                    pageNo = pageTotal;
                }

                logger.Info("pageNo:" + pageNo);
                display();
            }
        }


        private void showDetail(int headerId)
        {
            FormEquizData form = new FormEquizData();
            form.headerId = headerId;
            EquizDataHeaderModel model = EquizDataHeaderService.getInstance().queryById(headerId, 0, 0);
            form.header = model;

            form.ShowDialog();
        }

        private int delete(int headerId)
        {
            EquizDataHeaderModel model = new EquizDataHeaderModel();
            model.id = headerId;
           return  EquizDataHeaderService.getInstance().delete(model);
           
        }
        private String export(int headerId)
        {            //查询header

            EquizDataHeaderModel model = EquizDataHeaderService.getInstance().queryById(headerId,0,0);

            //导出文件
           return FileExport.getInstance().exportEquiz(textExportDir.Text,model);
        }

        private void displayDetail(int headerId)
        {

        }

        private void FormEquizHeader_Load(object sender, EventArgs e)
        {

        }

        private void buttonFirst_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo = 1;
            logger.Info("pageNo:" + pageNo);
            display();
        }

        private void buttonUp_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo--;
            if (pageNo < 1)
            {
                pageNo = 1;
            }
            logger.Info("pageNo:" + pageNo);
            display();
        }

        private void buttonDown_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo++;
            if (pageNo > pageTotal && pageTotal > 0)
            {
                pageNo = pageTotal;
            }

            logger.Info("pageNo:" + pageNo);
            display();
        }

        private void buttonLast_Click(object sender, EventArgs e)
        {
            logger.Info("pageTotal:" + pageTotal);
            pageNo = pageTotal;
            logger.Info("pageNo:" + pageNo);
             display();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void labelPageNo_Click(object sender, EventArgs e)
        {

        }
    }
}
