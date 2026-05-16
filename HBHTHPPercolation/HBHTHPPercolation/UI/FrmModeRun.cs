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

namespace HBHTHPPercolation
{
    public partial class FormModeRun : Form
    {
        public FormModeRun()
        {
            InitializeComponent();
        }

        private String pumpMode = Pump.DOUBLE_PUMP_PRESURE;

        private String bengA;

        private String bengB;
        public void DisplayByMode(String mode)
        {
            pumpMode = mode;

            lblRunMode.Text = mode;

            if (mode.Contains("压"))
            {
                label1.Text = Pump.CONSTANT_PRSURE_SETUP;
                label2.Text = Pump.PRESURE_UNIT;

                label3.Visible = false;
                label4.Visible = false;
                textBox2.Visible = false;
            }else if(mode.Contains("流"))
            {
                label1.Text = Pump.MAX_PRSURE;
                label2.Text = Pump.PRESURE_UNIT;

                label3.Text =Pump.CONSTANT_FLOW_SETUP;
                label4.Text = Pump.FLOW_UNIT;

                label3.Visible = true;
                label4.Visible = true;
                textBox2.Visible = true;
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMode_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void FormModeRun_Load(object sender, EventArgs e)
        {

            DisplayByMode(pumpMode);

        }

        private void lblRunMode_Click(object sender, EventArgs e)
        {

        }
    }
}
