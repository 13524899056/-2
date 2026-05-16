using HBHTHPPercolation.BLL;
using HBHTHPPercolation.DAL.DB.MODEL;
using HBHTHPPercolation.MODEL;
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
    public partial class FormParamSet : Form
    {
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        //委托
        public delegate void ButtonEventHandler(String data);

        //事件
        public event ButtonEventHandler OnDataSend;

        public int headerId { set; get; }

        public bool newHeaderId = true;
        public FormParamSet()
        {
            InitializeComponent();
            //添加事件
            Program.form.OnProcessCalculateK += (presureFlow) =>
            {
                return calculateK(presureFlow);
            };

            Program.form.testStopButtonSendHandler += () =>
            {
                textUserName.Text = "";
                textHeaderName.Text = "";
                textDescription.Text = "";
            };
        }

        private void textC4_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormParamSet_Load(object sender, EventArgs e)
        {

        }

        private double calculateK(PresureFlowModel pf)
        {
            logger.Info("计算渗透率参数:压力列表长={length}", pf.presures.Count);
            if (pf.presures.Count == 5)
            {
                logger.Info("压力=>入口压力={a}, 轴压={c},围压={d},出口压力={} ,回压={e}", pf.presures[0].Value,
                    pf.presures[1].Value, pf.presures[2].Value, pf.presures[3].Value, pf.presures[4].Value);
            }

            logger.Info("瞬时流量：{flow}", pf.flowmeter.Speed);
            getParams();

            double Gf = (pi * D * D) / (4 * L);

            float p1 = pf.presures[0].Value;
            float p2 = pf.presures[3].Value;

            float q = pf.flowmeter.Speed;

            double k = (C2 * q * μ) / (C1 * Gf * (p1 - p2));

            return k;
        }
        public int getFrequez()
        {
            String t = textFrequez.Text;
            int frequez = 1000;
            if (t == null || t == "")
            {
                return frequez;
            }
            else
            {
                try
                {
                    frequez = int.Parse(t);
                    if (frequez < 1000)
                    {
                        frequez = 1000;
                    }
                }
                catch (Exception e)
                {
                    frequez = 1000;
                }
            }
            return frequez;
        }
        private void getParams()
        {
            headerName = textHeaderName.Text;
            userName = textUserName.Text;
            description = textDescription.Text;
            String frequezStr = textFrequez.Text;
            string d = textD.Text;
            string l = textL.Text;
            string miu = textμ.Text;
            string c1 = textC1.Text;
            string c2 = textC2.Text;
            D = Convert.ToDouble(d);
            L = Convert.ToDouble(l);
            μ = Convert.ToDouble(miu);
            C1 = Convert.ToDouble(c1);
            C2 = Convert.ToDouble(c2);
            frequez = Convert.ToInt16(frequezStr);
            logger.Info(@"渗透率设定参数:d = {d} ,l={l},μ = {miu},c1 = {c1},c2 = {c2},
userName={userName},headerName={headerName},frequez={frequez}", d, l, miu, c1, c2, userName, headerName, frequez);

        }

        private double pi = 3.1415927;

        private double μ = 0f;

        private double D = 0f;

        private double L = 0f;

        private double C1 = 0f;

        private double C2 = 0f;

        private int frequez = 0;

        String headerName = "";
        String userName = "";
        String description = "";

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            OnDataSend.Invoke("confirm");
            //保持header数据到数据库
           
            saveHeaderData();



            this.Close();
        }

        private void saveHeaderData()
        {

            getParams();
            EquizDataHeaderModel model = new EquizDataHeaderModel();
            model.headerName = headerName;
            model.userName = userName;
            model.description = description;
            model.d = (float)D;
            model.l = (float)L;
            model.c1 = (float)C1;
            model.c2 = (float)C2;
            model.miu = (float)μ;

            model.frequence = frequez;
            if (newHeaderId)
            {
                headerId = EquizDataHeaderService.getInstance().add(model);
                newHeaderId = false;
            }
            else
            {
                model.id = headerId;
                EquizDataHeaderService.getInstance().update(model);
            }
          

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            OnDataSend.Invoke("cancel");
            this.Close();
        }

        private void textFrequez_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
