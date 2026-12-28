using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class IfSweepDFB : UserControl
    {
        public IfSweepDFB()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = 0;
            comboBox4.SelectedIndex = 0;
            comboBox8.SelectedIndex = 0;
            label1.Text = lbText;

        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }

        public IfSweepParmater GetParamter()
        {
            try
            {
                IfSweepParmater tmp = new IfSweepParmater();
                tmp.IfRange = Convert.ToDouble(comboBox1.Text);
                tmp.IfStart = Convert.ToDouble(textBox1.Text);
                tmp.IfStep = Convert.ToDouble(textBox2.Text);
                tmp.IfStop = Convert.ToDouble(textBox3.Text);
                tmp.SourceDelay = Convert.ToDouble(textBox4.Text);
                tmp.NPLC = Convert.ToDouble(textBox5.Text);
                tmp.VfRange = Convert.ToDouble(comboBox2.Text);
                tmp.SweepMode = comboBox8.Text;
                tmp.PulseOnTime = Convert.ToDouble(textBox7.Text);
                tmp.PulseOffTime = Convert.ToDouble(textBox8.Text);
                tmp.PoRange = Convert.ToDouble(comboBox3.Text);
             
                tmp.RPoRange = Convert.ToDouble(comboBox4.Text);
                tmp.IsList = checkBox1.Checked;
                tmp.ListFilePath = textBox11.Text;

                tmp.PdRevseVotage = (double)numericUpDown1.Value;

                tmp.EAEnable = "OFF";
                tmp.EAVoltage = 0;
                tmp.SOAEnable = "OFF";
                tmp.SOACurrent = 0;
                tmp.SOASourceType = "Current";

                return tmp;
            }
            catch
            { }
            return new IfSweepParmater();
        }
        public void SetParamter(IfSweepParmater tmp)
        {
            try
            {
                comboBox1.Text = tmp.IfRange.ToString();
                textBox1.Text = tmp.IfStart.ToString();
                textBox2.Text = tmp.IfStep.ToString();
                textBox3.Text = tmp.IfStop.ToString();
                textBox4.Text = tmp.SourceDelay.ToString();
                textBox5.Text = tmp.NPLC.ToString();
                comboBox2.Text = tmp.VfRange.ToString();
                comboBox8.Text = tmp.SweepMode.ToString();
                textBox7.Text = tmp.PulseOnTime.ToString();
                textBox8.Text = tmp.PulseOffTime.ToString();
                comboBox3.Text = tmp.PoRange.ToString();
               
                comboBox4.Text = tmp.RPoRange.ToString();
                textBox11.Text = tmp.ListFilePath;
                checkBox1.Checked = tmp.IsList;
                numericUpDown1.Value = (decimal)tmp.PdRevseVotage;
            }
            catch
            { }
           
        }

        private void doubleCheck_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                double value = 0;
                TextBox txt = sender as TextBox;
                if (!double.TryParse(txt.Text, out value))
                {
                    MyMessageBox.Show(string.Format("数值输入异常 【{0}】，请重新输入！", new object[] { txt.Text }));
                    e.Cancel = true;
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
