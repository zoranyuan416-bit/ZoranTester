using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.测试条件设定
{
    public partial class MPDIV : UserControl
    {
        public MPDIV()
        {
            InitializeComponent();
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }

        public LMTMPDIVParamter GetParamter()
        {
            LMTMPDIVParamter tmp = new LMTMPDIVParamter();

            try
            {
                tmp.IRange = double.Parse(this.comboBox1.Text);
                tmp.VRange = double.Parse(this.comboBox2.Text);
                tmp.VStartLevel = double.Parse(this.textBox_Start.Text);
                tmp.VStepLevel = double.Parse(this.textBox_Step.Text);
                tmp.VEndLevel = double.Parse(this.textBox_Stop.Text);
            }
            catch
            { }
            return tmp;
        }
        public void SetParamter(LMTMPDIVParamter tmp)
        {
            try
            {
                this.textBox_Start.Text = tmp.VStartLevel.ToString();
                this.textBox_Stop.Text = tmp.VEndLevel.ToString();
                this.textBox_Step.Text = tmp.VStepLevel.ToString();
                this.comboBox1.Text = tmp.IRange.ToString();
                this.comboBox2.Text = tmp.VRange.ToString();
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
