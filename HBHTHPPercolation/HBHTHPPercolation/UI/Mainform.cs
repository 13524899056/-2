using HBHTHPPercolation.BLL;
using HBHTHPPercolation.CONSTANT;
using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.MODEL;
using HBHTHPPercolation.TOOL;
using HBHTHPPercolation.UI.QueryParam;
using NLog;
using NPOI.POIFS.Crypt.Dsig;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;

namespace HBHTHPPercolation.UI
{
    public partial class MainForm : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        //委托-压力
        public delegate void DataSendHandler(PresureLiveChart data);

        //事件-压力
        public event DataSendHandler OnDataSend;


        //委托-压力 checkbox
        public delegate void DataCheckBoxSendHandler(bool check, string title, System.Windows.Media.SolidColorBrush brush);

        //事件-压力
        public event DataCheckBoxSendHandler OnDataCheckBoxSend;

        //委托-流量
        public delegate void DataFlowSendHandler(String title, float speed, float total);

        //事件-流量
        public event DataFlowSendHandler OnDataFlowSend;


        //委托-流量 checkbox
        public delegate void DataFlowCheckBoxSendHandler(bool check, string title, System.Windows.Media.SolidColorBrush brush);

        //事件-流量
        public event DataFlowCheckBoxSendHandler OnDataFlowCheckBoxSend;

        //委托 计算渗透率
        public delegate double ProcessCaculateKHandler(PresureFlowModel data);

        public event ProcessCaculateKHandler OnProcessCalculateK;

        public delegate void DataFlowRadioButtonSendHandler(String no);

        //事件-流量
        public event DataFlowRadioButtonSendHandler OnFlowRadioButtonSend;

        public delegate void TestStopButtonSendHandler();

        //事件-流量
        public event TestStopButtonSendHandler testStopButtonSendHandler;

        public List<CheckBox> presureCheckBoxes { get; set; }

        public List<CheckBox> flowCheckBoxes { get; set; }

        FormParamSet formParamSet;
        public MainForm()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        FrmModeSelect frmModeSelect = new FrmModeSelect();

        FormModeRun frmModeRun = new FormModeRun();
        private void MainForm_Load(object sender, EventArgs e)
        {

            init();
            Timer1();



            // 1. 设置背景透明
            //  lblOutletPresure.BackColor = Color.Transparent;

            // 2. 改变父容器（这一步会导致坐标系基准改变）
            // lblOutletPresure.Parent = pictureBox1;

            // 3. 【关键】重新设置位置
            // 如果你想让 Label 保持在窗体上的绝对位置不变，需要转换坐标：
            // PointToClient 将窗体的坐标转换为相对于 pictureBox 的坐标
            // lblOutletPresure.Location = pictureBox1.PointToClient(lblOutletPresure.Location);
            Size = Screen.PrimaryScreen.Bounds.Size;
        }

        private void init()
        {
            // 1. 清空 Panel 中已有的控件（如果需要切换功能）
            //   panel18.Controls.Clear();

            // 2. 设置子窗体属性
            frmModeSelect.TopLevel = false; // 设置为非顶级窗体
            frmModeSelect.FormBorderStyle = FormBorderStyle.None; // 无边框
            frmModeSelect.Dock = DockStyle.Fill; // 填充整个 Panel

            frmModeRun.TopLevel = false; // 设置为非顶级窗体
            frmModeRun.FormBorderStyle = FormBorderStyle.None; // 无边框
            frmModeRun.Dock = DockStyle.Fill; // 填充整个 Panel

            // 3. 将子窗体添加到 Panel 中
            //  panel18.Controls.Add(frmModeSelect);
            // panel18.Controls.Add(frmModeRun);
            // 4. 显示子窗体

            frmModeRun.Show();
            frmModeSelect.Show();
            frmModeSelect.Visible = false;

            //压力图标form
            FormPresureLiveChart formChart = new FormPresureLiveChart();
            formChart.TopLevel = false; // 设置为非顶级窗体
            formChart.FormBorderStyle = FormBorderStyle.None; // 无边框
            formChart.Dock = DockStyle.Fill; // 填充整个 Panel
            formChart.Show();
            panelChart.Controls.Add(formChart);

            //流量图表form
            FormFlowLiveChart formFlowChar = new FormFlowLiveChart();
            formFlowChar.TopLevel = false; // 设置为非顶级窗体
            formFlowChar.FormBorderStyle = FormBorderStyle.None; // 无边框
            formFlowChar.Dock = DockStyle.Fill; // 填充整个 Panel
            formFlowChar.Show();
            panelFlow.Controls.Add(formFlowChar);


            formParamSet = new FormParamSet();
            // formFlowChar.TopLevel = false; // 设置为非顶级窗体
            // formFlowChar.FormBorderStyle = FormBorderStyle.None; // 无边框
            // formFlowChar.Dock = DockStyle.Fill; // 填充整个 Panel
            //formFlowChar.Show();
            //监听参数设置确认 按钮
            canStartTest = false;
            formParamSet.OnDataSend += (a) =>
            {

                setStartTest(a);
            };


            frmModeSelect.OnDataSent += (a) =>
            {

                modeRun(a);
            };


            InitAddCheckBoxes();

            radioFlow1.Checked = true;



        }

        private bool canStartTest = false;

        private void setStartTest(String a)
        {
            if (a == "confirm")
            {
                canStartTest = true;
            }
            if (a == "cancel")
            {
                canStartTest = false;
            }

        }
        private void InitAddCheckBoxes()
        {
            //压力checkbox
            presureCheckBoxes = new List<CheckBox>();
            presureCheckBoxes.Add(checkBox1);
            presureCheckBoxes.Add(checkBox2);
            presureCheckBoxes.Add(checkBox3);
            presureCheckBoxes.Add(checkBox4);
            presureCheckBoxes.Add(checkBox5);
            presureCheckBoxes.Add(checkBox6);
            presureCheckBoxes.Add(checkBox7);
            //默认选中
            checkBox1.Checked = true;

            //流量checkbox

            // OnDataCheckBoxSend.Invoke(checkBox1.Checked, "1", System.Windows.Media.Brushes.Green);
        }
        private void Timer1()
        {
            //  PresureTimer();
            //  Flowmeter1Timer();
            // Flowmeter2Timer();
            mcgsTime();
             calculateTimer();
        }

        Timer mcgsTimer = new Timer();
        Timer calTimer = new Timer();

        private void mcgsTime()
        {
            mcgsTimer.Interval = 1000; // 设置定时器间隔为1000毫秒（1秒）
            mcgsTimer.Tick += new EventHandler(McgsTimerEventProcess);
            mcgsTimer.Start();
        }

        McgsModel model;

        private bool needWriteBack = true;
        private async void McgsTimerEventProcess(object sender, EventArgs e)
        {

            logger.Info("读取mcgs.....开始.....");
            //   model = await BengService.getInstance().readFromMcgs();


            model = await Task<McgsModel>.Run(() =>
            {
                return BengService.getInstance().readFromMcgs();

            });

            if (model == null)
            {
                logger.Info("读取mcgs...未读到数据.....");
                return;
            }
            logger.Info("读取mcgs.....结束.....");
            //启停
            int runStatus = model.hyb_run;
            if (runStatus == 0)
            {
                labelRunStatus.Text = "停止";
            }
            if (runStatus == 1)
            {
                labelRunStatus.Text = "运行";
            }

            //压力、流量
            float abengPresure = model.hyb_press_pv;
            float bbengPresure = model.hyb2_press_pv;
            float flowL = model.hyb_j1_l;
            float bengFlow = model.hyb_j1_ml;
            bengFlow = flowL * 1000 + bengFlow;
            labelAbengPresure.Text = abengPresure.ToString();
            labelBBengPresure.Text = bbengPresure.ToString();

            textTotalFlow.Text = bengFlow.ToString();

            if (!textFlowSet.Focused)
            {
                textFlowSet.Text = model.hyb_flow_set.ToString();
            }
            int runMode = RunmodeCheck(model.hyb_mode);
            needWriteBack = false;
            if (runMode == 0)//无
            {

                radioButton1.Checked = false;
                radioButton2.Checked = false;

                panelFlowSet.Visible = false;
            }

            if (runMode == 1)//恒压
            {
                radioButton1.Checked = true;
                radioButton2.Checked = false;

                panelFlowSet.Visible = false;

                labelPresureorMaxSet.Text = "恒压模式";
                if (!textPressSetValue.Focused)
                {
                    textPressSetValue.Text = model.hyb_press_set.ToString();
                }
            }

            if (runMode == 2)//横流
            {
                radioButton1.Checked = false;
                radioButton2.Checked = true;

                panelFlowSet.Visible = true;
                labelPresureorMaxSet.Text = "压力上限";

                if (!textPressSetValue.Focused)
                {
                    textPressSetValue.Text = model.hyb_flow_upP.ToString();
                }
                textFlowSet.Visible = true;

            }
            needWriteBack = true;

        }
        /**
         * 运行模式 0 ：无， 1：恒压模式 2：横流模式
         */
        string[] runMode = { "无", "恒压模式", "横流模式" };
        private int RunmodeCheck(int mode)
        {
            if (model == null)
            {
                return -1;
            }
            int m = 0;
            if (mode == 0)
            {
                m = 0;
            }
            if (mode == 21 || mode == 11 || mode == 1)
            {
                m = 1;
            }
            if (mode == 22 || mode == 12 || mode == 2)
            {
                m = 2;
            }
            return m;
        }
        /**
         * 
         * 定时采样 计算 calTimer.Interval = 1000; // 设置定时器间隔为1000毫秒（1秒）
            calTimer.Tick += new EventHandler(CalculateTimerEventProcessor);渗透率
         * 
         */
        private void calculateTimer()
        {

            calTimer.Interval = 1000; // 设置定时器间隔为1000毫秒（1秒）
            calTimer.Tick += new EventHandler(CalculateTimerEventProcessor);


        }

        private async void CalculateTimerEventProcessor(object sender, EventArgs e)
        {
            await CalculateKProcessor();
        }


        private async Task CalculateKProcessor()
        {
            //采样 压力
            var task1 = MainFormService.getInstance().readPresures();

            //采样流量

            var task2 = MainFormService.getInstance().readFlowmeter(2);

            var task3 = MainFormService.getInstance().readFlowmeter(3);

            if (radioFlow1.Checked)
            {
                await Task.WhenAll(task1, task2);
            }
            if (radioFlow1.Checked)
            {
                await Task.WhenAll(task1, task3);
            }


            List<Presure> presureList = await task1;
            Flowmeter flowmeter1 = null;
            if (radioFlow1.Checked)
            {
                flowmeter1 = await task2;
            }
            else
            {
                flowmeter1 = new Flowmeter();
            }
            Flowmeter flowmeter2 = null;
            if (radioFlow2.Checked)
            {
                flowmeter2 = await task3;
            }
            else
            {
                flowmeter2 = new Flowmeter();
            }
            PresureFlowModel model = new PresureFlowModel();
            model.presures = presureList;
            if (radioFlow1.Checked)
            {
                model.flowmeter = flowmeter1;
            }
            if (radioFlow2.Checked)
            {
                model.flowmeter = flowmeter2;
            }

            model.timestamp = DateTime.Now;
            double k = 0;

            //计算渗透率 获取到了压力和流量 才调用
            if (presureList != null && presureList.Count == 5)
            {
                //打印出计算渗透率参数


                //计算渗透率
                k = OnProcessCalculateK.Invoke(model);
            }
            else
            {
                logger.Info("没有获取到压力值，不计算渗透率");
                return;
            }
            //
            displayPresureandFlowmeter(model, flowmeter1, flowmeter2);
            //持久化此次采用和渗透率
            persistQEquizData(presureList, model, k);

            //图表展示
            //  count++;
            // if (count < -1)
            {
                displayChart(presureList, model, k);
                count = 0;
            }

        }
        int count = 0;
        private void displayChart(List<Presure> presureList, PresureFlowModel model, double k)
        {
            //调用实时图形
            PresureLiveChart chart = new PresureLiveChart();
            chart.Presures = presureList;

            Presure presure = new Presure();
            presure.Value = model.flowmeter.Speed;

            presureList.Add(presure);

            presure = new Presure();
            presure.Value = (float)k;
            presureList.Add(presure);
            chart.timestamp = model.timestamp;
            if (k > 100000 || k < -100000)
            {
                logger.Info(@"k={k}超出正常范围", k);
                presure.Value = 0;
                //  return;
            }
            OnDataSend.Invoke(chart);
            logger.Info("我有新数了，图表快显示");
        }

        private void displayPresureandFlowmeter(PresureFlowModel model, Flowmeter flowmeter1, Flowmeter flowmeter2)
        {
            try
            {
                lblEnterPresure.Text = model.presures[0].Value.ToString();
                lblAxialPresure.Text = model.presures[1].Value.ToString();
                lblConfiningPresure.Text = model.presures[2].Value.ToString();
                lblExitPresure.Text = model.presures[3].Value.ToString();
                lblOutletPresure.Text = model.presures[4].Value.ToString();
                lblFlowSpeed1.Text = flowmeter1.Speed.ToString();
                lblFlowTotal1.Text = flowmeter1.Total.ToString();
                lblFlowSpeed2.Text = flowmeter2.Speed.ToString();
                lblFlowTotal2.Text = flowmeter2.Total.ToString();

            }
            catch (Exception ex)
            {
                logger.Error(ex.ToString());
            }

        }
        private void persistQEquizData(List<Presure> presureList, PresureFlowModel model, double k)
        {
            EquizData data = new EquizData();

            data.enterPresure = presureList[0].Value;

            data.zhouPresure = presureList[1].Value;

            data.weiPresure = presureList[2].Value;
            data.exitPresure = presureList[3].Value;
            data.backPresure = presureList[4].Value;

            data.totalFlow1 = model.flowmeter.Total;
            data.curFlow1 = model.flowmeter.Speed;

            data.k = (float)k;

            data.timestamp = model.timestamp;
            data.headerId = formParamSet.headerId;

            EquizDataService.getInstance().add(data);


        }
        private void PresureTimer()
        {
            Timer timer = new Timer();
            timer.Interval = 1000; // 设置定时器间隔为1000毫秒（1秒）
            timer.Tick += new EventHandler(PresureTimerEventProcessor);
            timer.Start();
        }
        private void Flowmeter1Timer()
        {
            Timer timer = new Timer();
            timer.Interval = 1000; // 设置定时器间隔为1000毫秒（1秒）
            timer.Tick += new EventHandler(Flowmeter1TimerEventProcessor);
            timer.Start();
        }
        private void Flowmeter2Timer()
        {
            Timer timer = new Timer();
            timer.Interval = 1000; // 设置定时器间隔为1000毫秒（1秒）
            timer.Tick += new EventHandler(Flowmeter2TimerEventProcessor);
            timer.Start();
        }
        private async void PresureTimerEventProcessor(object sender, EventArgs e)
        {
            //  List<Presure> presureList = await MainFormService.getInstance().dealPresure(1,1,1);
            List<Presure> presureList = await MainFormService.getInstance().readPresures();
            PresureLiveChart chart = new PresureLiveChart();
            chart.Presures = presureList;

            if (presureList != null && presureList.Count == 5)
            {
                lblEnterPresure.Text = presureList[0].Value.ToString("F2");
                lblAxialPresure.Text = presureList[1].Value.ToString("F2");
                lblConfiningPresure.Text = presureList[2].Value.ToString("F2");
                lblExitPresure.Text = presureList[3].Value.ToString("F2");
                lblOutletPresure.Text = presureList[4].Value.ToString("F2");

                //图标显示
                OnDataSend.Invoke(chart);
                logger.Info("我有新数了，图表快显示");
            }
            // OnDataSend.Invoke(chart);
            logger.Info("我没有新数据，图表不显示");
        }

        private async void Flowmeter1TimerEventProcessor(object sender, EventArgs e)
        {
            //读取流量计1
            Flowmeter flowmeter = await MainFormService.getInstance().readFlowmeter(2);
            lblFlowSpeed1.Text = flowmeter.Speed.ToString("F2");
            lblFlowTotal1.Text = flowmeter.Total.ToString("F2");
            OnDataFlowSend.Invoke("1", Convert.ToSingle(lblFlowSpeed1.Text), Convert.ToSingle(lblFlowTotal1.Text));
        }

        private async void Flowmeter2TimerEventProcessor(object sender, EventArgs e)
        {

            //读取流量计2
            Flowmeter flowmeter = await MainFormService.getInstance().readFlowmeter(3);
            lblFlowSpeed2.Text = flowmeter.Speed.ToString("F2");
            lblFlowTotal2.Text = flowmeter.Total.ToString("F2");

            OnDataFlowSend.Invoke("2", Convert.ToSingle(lblFlowSpeed2.Text), Convert.ToSingle(lblFlowTotal2.Text));
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("I can show!");
            //重置累积流量
            await MainFormService.getInstance().ResetTotalFlowmeter(2);

            await MainFormService.getInstance().ResetTotalFlowmeter(3);
        }




        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel7_Paint(object sender, PaintEventArgs e)
        {

        }

        String currPumpMode = Pump.DOUBLE_PUMP_PRESURE;
        private void btnModeSelect_Click(object sender, EventArgs e)
        {
            modeRun(currPumpMode);

        }

        private void modeRun(String mode)
        {
            if (frmModeRun.Visible)
            {
                frmModeRun.Visible = false;
            }
            else
            {
                frmModeRun.Visible = true;
                // grpMode.Text = "运行模式";
                // btnMode.Text = "模式选择";
            }


            if (frmModeSelect.Visible)
            {
                frmModeSelect.Visible = false;
            }
            else
            {
                frmModeSelect.Visible = true;
                //grpMode.Text = "模式选择";
                // btnMode.Text = "运行模式";
            }
            frmModeRun.DisplayByMode(mode);
        }
        private void panel17_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            FrmSetup setup = new FrmSetup();
            setup.ShowDialog();
        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel18_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblOutletPresure_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            OnDataCheckBoxSend.Invoke(checkBox1.Checked, "1", System.Windows.Media.Brushes.Green);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            OnDataCheckBoxSend.Invoke(checkBox2.Checked, "2", System.Windows.Media.Brushes.Red);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            OnDataCheckBoxSend.Invoke(checkBox3.Checked, "3", System.Windows.Media.Brushes.Yellow);
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            OnDataCheckBoxSend.Invoke(checkBox4.Checked, "4", System.Windows.Media.Brushes.SlateBlue);
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            OnDataCheckBoxSend.Invoke(checkBox5.Checked, "5", System.Windows.Media.Brushes.Gray);
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            OnDataCheckBoxSend.Invoke(checkBox6.Checked, "6", System.Windows.Media.Brushes.Brown);
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            OnDataCheckBoxSend.Invoke(checkBox7.Checked, "7", System.Windows.Media.Brushes.Black);
        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }



        private void panelFlow_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelChart_Paint(object sender, PaintEventArgs e)
        {

        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            canStartTest = false;
            btnStartTest.Tag = "0";
            formParamSet.ShowDialog(this);


        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            // 确保在其他初始化完成后执行
            Size = Screen.PrimaryScreen.Bounds.Size;
        }

        private void tableLayoutPanel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        /**
         * 累积流量置零
         */
        private async void btnClear1_Click(object sender, EventArgs e)
        {
            //设置控制方式为数字控制方式
            await MainFormService.getInstance().WriteFlowmeter(2, 116, 26);
            //重置
            await MainFormService.getInstance().ResetTotalFlowmeter(2);
        }

        private async void btnClea2_Click(object sender, EventArgs e)
        {
            //设置控制方式为数字控制方式
            await MainFormService.getInstance().WriteFlowmeter(3, 116, 26);
            //重置
            await MainFormService.getInstance().ResetTotalFlowmeter(3);
        }


        /**
         * 
         * 启动泵
         */
        private async void btnSS_Click(object sender, EventArgs e)
        {
            await BengService.getInstance().Write(18, 1);

        }

        private void setBtnVisible(bool visible)
        {
            // btnSuckA.Visible = visible;
            //btnSuckB.Visible = visible;
            //btnDrainageA.Visible = visible;
            //btnDrainageB.Visible = visible;
        }

        string[] modes = { "A泵吸液", "A泵排液", "B泵吸液", "B泵排液" };
        private void btnSuckA_Click(object sender, EventArgs e)
        {
            frmModeRun.DisplayByMode(modes[0]);

        }

        private void btnDrainageA_Click(object sender, EventArgs e)
        {
            frmModeRun.DisplayByMode(modes[1]);
        }

        private void btnSuckB_Click(object sender, EventArgs e)
        {
            frmModeRun.DisplayByMode(modes[2]);
        }

        private void btnDrainageB_Click(object sender, EventArgs e)
        {
            frmModeRun.DisplayByMode(modes[3]);
        }

        private void btnQueryTest_Click(object sender, EventArgs e)
        {
            FormEquizHeader form = new FormEquizHeader();
            form.Show();
        }

        bool ssTest = false;
        private void btnStartTest_Click(object sender, EventArgs e)
        {
            if (!canStartTest)
            {
                MessageBox.Show("请先设置实验参数，并确认！");
                return;
            }

            int frequez = formParamSet.getFrequez();
            if (ssTest)
            {
                ssTest = false;
                calTimer.Stop();
                btnStartTest.Text = "开始实验";
                Color highlightColor = SystemColors.Highlight;
                btnStartTest.BackColor = highlightColor;
                radioFlow1.Enabled = true;
                radioFlow2.Enabled = true;
                button1.Enabled = true;
                testStopButtonSendHandler.Invoke();

            }
            else
            {
                //开始实验
                //
                formParamSet.newHeaderId = true;

                calTimer.Interval = frequez;
                ssTest = true;
                calTimer.Start();
                btnStartTest.Text = "停止实验";
                btnStartTest.BackColor = Color.RosyBrown;
                radioFlow1.Enabled = false;
                radioFlow2.Enabled = false;
                button1.Enabled = false;
                //设置实验开始时间
                int headerId = formParamSet.headerId;
                EquizDataHeaderModel model = new EquizDataHeaderModel();
                model.id = headerId;
                EquizDataHeaderService.getInstance().update(model);
            }
        }

        private void radioFlow1_CheckedChanged(object sender, EventArgs e)
        {
            OnFlowRadioButtonSend.Invoke("1");
        }

        private void radioFlow2_CheckedChanged(object sender, EventArgs e)
        {
            OnFlowRadioButtonSend.Invoke("2");
        }

        private void tableLayoutPicture_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void buttonSet_Click(object sender, EventArgs e)
        {
            int mode = RunmodeCheck(model.hyb_mode);

            String v1 = textPressSetValue.Text;




            //恒流
            if (model != null && mode == 2)
            {
                ushort d = Convert.ToUInt16(v1);

                await BengService.getInstance().Write(32, d);//压力上限
            }
            else
            {
                float value = Convert.ToSingle(v1);
                value = value * 100;
                ushort[] data = ModbusConvert.ConverToUShort(value);
                await BengService.getInstance().WriteMulti(20, data);
            }

        }

        /**
         * 停止泵   泵控制启停
         * 
         */
        private async void button2_Click(object sender, EventArgs e)
        {
            await BengService.getInstance().Write(18, 0);
        }

        /**
         * 泵运行模式地址20  对应19
         */
        private async void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (!needWriteBack)
            {
                return;
            }


            await BengService.getInstance().Write(19, 21);
        }

        private async void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (!needWriteBack)
            {
                return;
            }

            await BengService.getInstance().Write(19, 22);
        }

        private async void buttonFlowSet_Click(object sender, EventArgs e)
        {
            String v2 = textFlowSet.Text;
            float value = Convert.ToSingle(v2);
            value = value * 100;
            ushort[] data = ModbusConvert.ConverToUShort(value);

            await BengService.getInstance().WriteMulti(22, data);
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            ushort[] data = { 0, 0, 0, 0 };
            await BengService.getInstance().WriteMulti(33, data);
        }
    }
}
