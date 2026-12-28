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
    public partial class EASweepSoomth : UserControl
    {
        public EASweepSoomth()
        {
            InitializeComponent();
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }

        public EASweepAverage GetParamter()
        {
            try
            {
                EASweepAverage tmp = new EASweepAverage();
                tmp.PoTimes = Convert.ToInt16(textBox1.Text);
                tmp.PoWidth = Convert.ToDouble(textBox2.Text);
                tmp.EACurTimes = Convert.ToInt16(textBox3.Text);
                tmp.EACurWidth = Convert.ToDouble(textBox4.Text);

                tmp.SeTimes = Convert.ToInt16(textBox5.Text);
                tmp.SeWidth = Convert.ToDouble(textBox6.Text);

                tmp.RearPoTimes = Convert.ToInt16(textBox9.Text);
                tmp.RearPoWidth = Convert.ToDouble(textBox10.Text);

                tmp.AttTimes = Convert.ToInt16(textBox7.Text);
                tmp.AttWidth = Convert.ToDouble(textBox11.Text);

                tmp.EARdTimes = Convert.ToInt16(textBox8.Text);
                tmp.EARdWidth = Convert.ToDouble(textBox12.Text);
                return tmp;
            }
            catch
            { }
            return new EASweepAverage();
        }
        public void SetParamter(EASweepAverage tmp)
        {
            try
            {
                textBox1.Text = tmp.PoTimes.ToString();
                textBox2.Text = tmp.PoWidth.ToString();
                textBox3.Text = tmp.EACurTimes.ToString();
                textBox4.Text = tmp.EACurWidth.ToString();
                textBox5.Text = tmp.SeTimes.ToString();
                textBox6.Text = tmp.SeWidth.ToString();
                textBox9.Text = tmp.RearPoTimes.ToString();
                textBox10.Text = tmp.RearPoWidth.ToString();

                textBox7.Text = tmp.AttTimes.ToString();
                textBox11.Text = tmp.AttWidth.ToString();
                textBox8.Text = tmp.EARdTimes.ToString();
                textBox12.Text = tmp.EARdWidth.ToString();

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
