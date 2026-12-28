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
    public partial class SpectrumWideSpan : UserControl
    {
        public SpectrumWideSpan()
        {
            InitializeComponent();
            comboBox2.SelectedIndex = 0;
            comboBox7.SelectedIndex = 0;
        }
        public SpectrumParameterWide GetParameter()
        {
            try
            {
                SpectrumParameterWide tmp = new SpectrumParameterWide();
                tmp.LDDriveSel = comboBox1.Text;
                tmp.FixPower = Convert.ToDouble(textBox1.Text);
                tmp.IthKValue = Convert.ToDouble(textBox2.Text);
                tmp.IthBValue = Convert.ToDouble(textBox3.Text);
                tmp.LDDriverMode = comboBox2.Text;
                tmp.PulseOnTime = Convert.ToDouble(textBox5.Text);
                tmp.PulseOffTime = Convert.ToDouble(textBox6.Text);
                tmp.CenterWL = Convert.ToDouble(textBox7.Text);
                tmp.Span = Convert.ToDouble(textBox8.Text);
                tmp.RefLevel = Convert.ToDouble(textBox9.Text);
                tmp.Resolution = Convert.ToDouble(textBox10.Text);
                tmp.Sensitivity = comboBox7.Text;
                tmp.SweepPoints = Convert.ToDouble(textBox12.Text);
                tmp.AverageTimes = (textBox13.Text);
                tmp.SweepSpeed = textBox14.Text;
                tmp.LogScale = Convert.ToDouble(textBox15.Text);
               
                return tmp;
            }
            catch
            {
            }
            return new SpectrumParameterWide();
        }
        public void SetParameter(SpectrumParameterWide tmp)
        {
            try
            {

                comboBox1.Text = tmp.LDDriveSel;
                textBox1.Text = tmp.FixPower.ToString();
                textBox2.Text = tmp.IthKValue.ToString();
                textBox3.Text = tmp.IthBValue.ToString();
                comboBox2.Text = tmp.LDDriverMode.ToString();
                textBox5.Text = tmp.PulseOnTime.ToString();
                textBox6.Text = tmp.PulseOffTime.ToString();
                textBox7.Text = tmp.CenterWL.ToString();
                textBox8.Text = tmp.Span.ToString();
                textBox9.Text = tmp.RefLevel.ToString();
                textBox10.Text = tmp.Resolution.ToString();
                comboBox7.Text = tmp.Sensitivity.ToString();
                textBox12.Text = tmp.SweepPoints.ToString();
                textBox13.Text = tmp.AverageTimes.ToString();
                textBox14.Text = tmp.SweepSpeed.ToString();
                textBox15.Text = tmp.LogScale.ToString();
               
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
