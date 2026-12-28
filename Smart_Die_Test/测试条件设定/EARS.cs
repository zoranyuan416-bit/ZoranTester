using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.测试条件设定
{
    public partial class EARS : UserControl
    {
        public EARS()
        {
            InitializeComponent();
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public EARSParas GetParamter()
        {
            EARSParas tmp = new EARSParas();

            try
            {
                tmp.VfRange = double.Parse(this.comboBox2.Text);
                tmp.IfStart = double.Parse(this.textBox_Start.Text);
                tmp.IfStep = double.Parse(this.textBox_Step.Text);
                tmp.IfStop = double.Parse(this.textBox_Stop.Text);
                tmp.NPLC = double.Parse(this.textBox_Nplc.Text);
                tmp.SourceDelay = double.Parse(this.textBox_SourceDelay.Text);
                tmp.IfRange = double.Parse(this.comboBox1.Text);
                tmp.SweepMode = comboBox3.Text;
                tmp.PulseOnTime = double.Parse(this.textBox1.Text);
                tmp.PulseOffTime = double.Parse(this.textBox2.Text);
            }
            catch
            { }
            return tmp;
        }
        public void SetParamter(EARSParas tmp)
        {
            try
            {
                this.textBox_Start.Text = tmp.IfStart.ToString();
                this.textBox_Stop.Text = tmp.IfStop.ToString();
                this.textBox_Step.Text = tmp.IfStep.ToString();
                this.textBox_Nplc.Text = tmp.NPLC.ToString();
                this.textBox_SourceDelay.Text = tmp.SourceDelay.ToString();
                this.comboBox1.Text = tmp.IfRange.ToString();
                this.comboBox2.Text = tmp.VfRange.ToString();

                this.comboBox3.Text = tmp.SweepMode;
                this.textBox1.Text = tmp.PulseOnTime.ToString();
                this.textBox2.Text = tmp.PulseOffTime.ToString();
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
