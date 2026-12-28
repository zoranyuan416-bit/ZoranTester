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
    public partial class FFTSweep : UserControl
    {
        public FFTSweep()
        {
            InitializeComponent();
            label1.Text = lbText;
            comboBox1.SelectedIndex = 0;
            comboBox5.SelectedIndex = 0;
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public FFPSweepParameter GetParameter()
        {
            try
            {
                FFPSweepParameter tmp = new FFPSweepParameter();
                tmp.LDDriveSel = comboBox1.Text;
                tmp.FixPower = Convert.ToDouble(textBox1.Text);
                tmp.IthKValue = Convert.ToDouble(textBox2.Text);
                tmp.IthBValue = Convert.ToDouble(textBox3.Text);
                tmp.LDDriverMode = comboBox5.Text;
                tmp.PulseOnTime = Convert.ToDouble(textBox5.Text);
                tmp.PulseOffTime = Convert.ToDouble(textBox6.Text);
                tmp.EAEnable = comboBox4.Text;
                tmp.EAVoltage = Convert.ToDouble(textBox26.Text);
                tmp.SOAEnable = comboBox3.Text;
                tmp.SOASourceType = comboBox2.Text;
                tmp.SOACurrent = Convert.ToDouble(textBox28.Text);
                tmp.FFPGain = Convert.ToDouble(textBox12.Text);
                tmp.SourceDelay = Convert.ToDouble(textBox13.Text);
                tmp.ReadAperture = Convert.ToDouble(textBox4.Text);
                tmp.ReadRange = Convert.ToDouble(comboBox6.Text);
                tmp.SmoothWid = Convert.ToInt32(textBox14.Text);
                tmp.SmoothCount = Convert.ToInt32(textBox7.Text);


                return tmp;
            }
            catch
            {
            }
            return new FFPSweepParameter();
        }
        public void SetParameter(FFPSweepParameter tmp)
        {
            try
            {
                comboBox1.Text = tmp.LDDriveSel;
                textBox1.Text = tmp.FixPower.ToString();
                textBox2.Text = tmp.IthKValue.ToString();
                textBox3.Text = tmp.IthBValue.ToString();
                comboBox5.Text = tmp.LDDriverMode.ToString();
                textBox5.Text = tmp.PulseOnTime.ToString();
                textBox6.Text = tmp.PulseOffTime.ToString();
                comboBox4.Text = tmp.EAEnable;
                textBox26.Text = tmp.EAVoltage.ToString();
                comboBox3.Text = tmp.SOAEnable;
                comboBox2.Text = tmp.SOASourceType;
                textBox28.Text = tmp.SOACurrent.ToString();
                textBox12.Text = tmp.FFPGain.ToString();
                textBox13.Text = tmp.SourceDelay.ToString();
                textBox4.Text = tmp.ReadAperture.ToString();
                comboBox6.Text = tmp.ReadRange.ToString();
                textBox14.Text = tmp.SmoothWid.ToString();
                textBox7.Text = tmp.SmoothCount.ToString();
            }
            catch
            {
            }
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
