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
    public partial class IfSweepGraphParameter : UserControl
    {
        public IfSweepGraphParameter()
        {
            InitializeComponent();
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public IfSweepGraphModel GetParamter()
        {
            try
            {
                IfSweepGraphModel tmp = new IfSweepGraphModel();
                tmp.LdCurScale = Convert.ToDouble(textBox1.Text);
                tmp.LdCurDiv = Convert.ToDouble(textBox2.Text);
                tmp.VfScale = Convert.ToDouble(textBox3.Text);
                tmp.VfDiv = Convert.ToDouble(textBox4.Text);
                tmp.PoScale = Convert.ToDouble(textBox5.Text);
                tmp.PoDiv = Convert.ToDouble(textBox6.Text);
                tmp.SeScale = Convert.ToDouble(textBox7.Text);
                tmp.SeDiv = Convert.ToDouble(textBox8.Text);
                tmp.RdScale = Convert.ToDouble(textBox9.Text);
                tmp.RdDiv = Convert.ToDouble(textBox10.Text);
                tmp.RearPoScale = Convert.ToDouble(textBox11.Text);
                tmp.RearPoDiv = Convert.ToDouble(textBox12.Text);
                tmp.RearSeScale = Convert.ToDouble(textBox13.Text);
                tmp.RearSeDiv = Convert.ToDouble(textBox14.Text);
                tmp.EACurScale = Convert.ToDouble(textBox15.Text);
                tmp.EACurDiv = Convert.ToDouble(textBox16.Text);
                return tmp;
            }
            catch
            { }
            return new IfSweepGraphModel();
        }
        public void SetParamter(IfSweepGraphModel tmp)
        {
            try
            {
                textBox1.Text = tmp.LdCurScale.ToString();
                textBox2.Text = tmp.LdCurDiv.ToString();
                textBox3.Text = tmp.VfScale.ToString();
                textBox4.Text = tmp.VfDiv.ToString();
                textBox5.Text = tmp.PoScale.ToString();
                textBox6.Text = tmp.PoDiv.ToString();
                textBox7.Text = tmp.SeScale.ToString();
                textBox8.Text = tmp.SeDiv.ToString();
                textBox9.Text = tmp.RdScale.ToString();
                textBox10.Text = tmp.RdDiv.ToString();
                textBox11.Text = tmp.RearPoScale.ToString();
                textBox12.Text = tmp.RearPoDiv.ToString();
                textBox13.Text = tmp.RearSeScale.ToString();
                textBox14.Text = tmp.RearSeDiv.ToString();
                textBox15.Text = tmp.EACurScale.ToString();
                textBox16.Text = tmp.EACurDiv.ToString();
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
