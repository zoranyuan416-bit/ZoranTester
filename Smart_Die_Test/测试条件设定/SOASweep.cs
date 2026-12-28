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
    public partial class SOASweep : UserControl
    {
        public SOASweep()
        {
            InitializeComponent();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public SOASweepParameter GetParamter()
        {
            try
            {
                SOASweepParameter tmp = new SOASweepParameter();
                tmp.IfRange = Convert.ToDouble(comboBox1.Text);
                tmp.IfStart = Convert.ToDouble(textBox1.Text);
                tmp.IfStep = Convert.ToDouble(textBox2.Text);
                tmp.IfStop = Convert.ToDouble(textBox3.Text);
                tmp.SourceDelay = Convert.ToDouble(textBox4.Text);
                tmp.NPLC = Convert.ToDouble(textBox5.Text);
                tmp.VfRange = Convert.ToDouble(comboBox2.Text);

                tmp.PdRevseVotage = (double)numericUpDown1.Value;
                tmp.PoRange = Convert.ToDouble(comboBox3.Text);
                tmp.RPoRange = Convert.ToDouble(comboBox4.Text);
                tmp.LDCurrent = Convert.ToDouble(textBox7.Text);
                tmp.EAVolt = Convert.ToDouble(textBox6.Text);

                tmp.DriveMode = comboBox8.Text;
                tmp.PulseOnTime = Convert.ToDouble(textBox8.Text);
                tmp.PulseOffTime = Convert.ToDouble(textBox9.Text);

                tmp.EAEnable = comboBox5.Text;

                return tmp;
            }
            catch
            { }
            return new SOASweepParameter();
        }
        public void SetParamter(SOASweepParameter tmp)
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
                numericUpDown1.Value = (decimal)tmp.PdRevseVotage;
                comboBox3.Text = tmp.PoRange.ToString();
                comboBox4.Text = tmp.RPoRange.ToString();
                textBox7.Text = tmp.LDCurrent.ToString();
                textBox6.Text = tmp.EAVolt.ToString();

                comboBox8.Text = tmp.DriveMode;
                textBox8.Text = tmp.PulseOnTime.ToString();
                textBox9.Text = tmp.PulseOffTime.ToString();

                comboBox5.Text = tmp.EAEnable;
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
