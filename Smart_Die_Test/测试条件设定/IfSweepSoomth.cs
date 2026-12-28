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
    public partial class IfSweepSoomth : UserControl
    {
        public IfSweepSoomth()
        {
            InitializeComponent();
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }

        public IfSweepAverage GetParamter()
        {
            try
            {
                IfSweepAverage tmp = new IfSweepAverage
                {
                    PoTimes = Convert.ToInt16(textBox1.Text),
                    PoWidth = Convert.ToDouble(textBox2.Text),
                    VfTimes = Convert.ToInt16(textBox3.Text),
                    VfWidth = Convert.ToDouble(textBox4.Text),
                    SeTimes = Convert.ToInt16(textBox5.Text),
                    SeWidth = Convert.ToDouble(textBox6.Text),
                    SeIth = Convert.ToDouble(textBox13.Text),
                    RdTimes = Convert.ToInt16(textBox7.Text),
                    RdWidth = Convert.ToDouble(textBox8.Text),
                    RdDel = Convert.ToDouble(textBox15.Text),
                    RearPoTimes = Convert.ToInt16(textBox9.Text),
                    RearPoWidth = Convert.ToDouble(textBox10.Text),
                    RearSeTimes = Convert.ToInt16(textBox11.Text),
                    BSeWidth = Convert.ToDouble(textBox12.Text),
                    BSeIth = Convert.ToDouble(textBox14.Text),
                    EACurTimes = Convert.ToInt16(textBox16.Text),
                    EACurWidth = Convert.ToDouble(textBox17.Text)
                };
                return tmp;
            }
            catch
            { }
            return new IfSweepAverage();
        }
        public void SetParamter(IfSweepAverage tmp)
        {
            try
            {
                textBox1.Text = tmp.PoTimes.ToString();
                textBox2.Text = tmp.PoWidth.ToString();
                textBox3.Text = tmp.VfTimes.ToString();
                textBox4.Text = tmp.VfWidth.ToString();
                textBox5.Text = tmp.SeTimes.ToString();
                textBox6.Text = tmp.SeWidth.ToString();
                textBox13.Text = tmp.SeIth.ToString();
                textBox7.Text = tmp.RdTimes.ToString();
                textBox8.Text = tmp.RdWidth.ToString();
                textBox15.Text = tmp.RdDel.ToString();
                textBox9.Text = tmp.RearPoTimes.ToString();
                textBox10.Text = tmp.RearPoWidth.ToString();
                textBox11.Text = tmp.RearSeTimes.ToString();
                textBox12.Text = tmp.BSeWidth.ToString();
                textBox14.Text = tmp.BSeIth.ToString();
                textBox16.Text = tmp.EACurTimes.ToString();
                textBox17.Text = tmp.EACurWidth.ToString();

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
