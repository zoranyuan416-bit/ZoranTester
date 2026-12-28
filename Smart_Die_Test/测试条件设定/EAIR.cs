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
    public partial class EAIR : UserControl
    {
        public EAIR()
        {
            InitializeComponent();
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }

        public EAIRParas GetParamter()
        {
            EAIRParas tmp = new EAIRParas();

            try
            {
                tmp.IfRange = double.Parse(this.comboBox1.Text);
                tmp.VfRange = double.Parse(this.comboBox2.Text);
                tmp.VfStart = double.Parse(this.textBox_Start.Text);
                tmp.VfStep = double.Parse(this.textBox_Step.Text);
                tmp.VfStop = double.Parse(this.textBox_Stop.Text);
                tmp.NPLC = double.Parse(this.textBox_Nplc.Text);
                tmp.SourceDelay = double.Parse(this.textBox_SourceDelay.Text);

            }
            catch
            { }
            return tmp;
        }
        public void SetParamter(EAIRParas tmp)
        {
            try
            {
                this.textBox_Start.Text = tmp.VfStart.ToString();
                this.textBox_Stop.Text = tmp.VfStop.ToString();
                this.textBox_Step.Text = tmp.VfStep.ToString();
                this.textBox_Nplc.Text = tmp.NPLC.ToString();
                this.textBox_SourceDelay.Text = tmp.SourceDelay.ToString();
                this.comboBox1.Text = tmp.IfRange.ToString();
                this.comboBox2.Text = tmp.VfRange.ToString();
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
                MyMessageBox.Show(exp.Message);
            }
        }
    }
}
