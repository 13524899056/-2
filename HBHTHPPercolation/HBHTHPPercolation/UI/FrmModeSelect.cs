using HBHTHPPercolation.CONSTANT;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static HBHTHPPercolation.FrmModeSelect;

namespace HBHTHPPercolation
{
    public partial class FrmModeSelect : Form
    {
        public FrmModeSelect()
        {
            InitializeComponent();
        }


        public delegate void DataSendHandler(String data);

        public event DataSendHandler OnDataSent;
        private void button1_Click(object sender, EventArgs e)
        {
            String a = Pump.DOUBLE_PUMP_PRESURE;
            OnDataSent.Invoke(a);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            String a = Pump.A_PUMP_PRESURE;
            OnDataSent.Invoke(a);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            String a = Pump.B_PUMP_PRESURE;
            OnDataSent.Invoke(a);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            String a = Pump.DOUBLE_PUMP_FLOW;
            OnDataSent.Invoke(a);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            String a = Pump.A_PUMP_FLOW;
            OnDataSent.Invoke(a);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            String a = Pump.B_PUMP_FLOW;
            OnDataSent.Invoke(a);
        }
    }
}
