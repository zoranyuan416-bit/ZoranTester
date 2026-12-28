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
    public partial class EARoFix : UserControl
    {
        public EARoFix()
        {
            InitializeComponent();
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public EARoFixParas GetParamter()
        {
            EARoFixParas tmp = new EARoFixParas();

            try
            {
                tmp.IfRange = double.Parse(this.comboBox1.Text);
                tmp.VfRange =double.Parse( this.comboBox2.Text);
                tmp.WaitTime = double.Parse(this.textBox_WaitTime.Text);
                tmp.Vr1 = double.Parse(this.textBox_Vr1.Text);
            }
            catch
            { }
            return tmp;
        }
        public void SetParamter(EARoFixParas tmp)
        {
            try
            {
                this.comboBox1.Text = tmp.IfRange.ToString();
                this.comboBox2.Text = tmp.VfRange.ToString();
                this.textBox_WaitTime.Text = tmp.WaitTime.ToString();
                this.textBox_Vr1.Text = tmp.Vr1.ToString();
          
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
