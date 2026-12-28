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
    public partial class EASweep : UserControl
    {
        public EASweep()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public EASweepParameter GetParamter()
        {
            try
            {
                EASweepParameter tmp = new EASweepParameter();
                tmp.VfRange = Convert.ToDouble(comboBox1.Text);
                tmp.VfStart = Convert.ToDouble(textBox1.Text);
                tmp.VfStep = Convert.ToDouble(textBox2.Text);
                tmp.VfStop = Convert.ToDouble(textBox3.Text);
                tmp.SourceDelay = Convert.ToDouble(textBox4.Text);
                tmp.NPLC = Convert.ToDouble(textBox5.Text);

                tmp.IfRange = Convert.ToDouble(comboBox2.Text);
                tmp.SweepMode = comboBox3.Text;
                tmp.PoRange = Convert.ToDouble(comboBox6.Text);
                tmp.BPoRange = Convert.ToDouble(comboBox7.Text);
                tmp.PdRevseVotage = (double)numericUpDown1.Value;
                tmp.LDCurrent = Convert.ToDouble(textBox7.Text);
                tmp.EACurrentClamp = Convert.ToDouble(textBox8.Text);
                tmp.SOAEnable = comboBox5.Text;
                tmp.SOACurrent = Convert.ToDouble(textBox9.Text);

                tmp.DriveMode = comboBox8.Text;
                tmp.PulseOnTime = Convert.ToDouble(textBox10.Text);
                tmp.PulseOffTime = Convert.ToDouble(textBox12.Text);
                tmp.EAVoltOffset = Convert.ToDouble(textBox6.Text);

                return tmp;
            }
            catch
            { }
            return new EASweepParameter();
        }
        public void SetParamter(EASweepParameter tmp)
        {
            try
            {
                comboBox1.Text = tmp.VfRange.ToString();
                textBox1.Text = tmp.VfStart.ToString();
                textBox2.Text = tmp.VfStep.ToString();
                textBox3.Text = tmp.VfStop.ToString();
                textBox4.Text = tmp.SourceDelay.ToString();
                textBox5.Text = tmp.NPLC.ToString();
                comboBox2.Text = tmp.IfRange.ToString();
                comboBox3.Text = tmp.SweepMode;
                comboBox6.Text = tmp.PoRange.ToString();
                comboBox7.Text = tmp.BPoRange.ToString();
                numericUpDown1.Value = (decimal)tmp.PdRevseVotage;
                textBox7.Text = tmp.LDCurrent.ToString();
                textBox8.Text = tmp.EACurrentClamp.ToString();

                comboBox5.Text = tmp.SOAEnable;
                textBox9.Text = tmp.SOACurrent.ToString();

                comboBox8.Text = tmp.DriveMode;
                textBox10.Text = tmp.PulseOnTime.ToString();
                textBox12.Text = tmp.PulseOffTime.ToString();
                textBox6.Text = tmp.EAVoltOffset.ToString();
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
