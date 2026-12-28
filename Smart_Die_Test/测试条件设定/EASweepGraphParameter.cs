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
    public partial class EASweepGraphParameter : UserControl
    {
        public EASweepGraphParameter()
        {
            InitializeComponent();
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public EASweepGraphModel GetParamter()
        {
            try
            {
                EASweepGraphModel tmp = new EASweepGraphModel();
                tmp.VfScale = Convert.ToDouble(textBox1.Text);
                tmp.VfDiv = Convert.ToDouble(textBox2.Text);
                tmp.EACurScale = Convert.ToDouble(textBox3.Text);
                tmp.EACurDiv = Convert.ToDouble(textBox4.Text);
                tmp.PoScale = Convert.ToDouble(textBox5.Text);
                tmp.PoDiv = Convert.ToDouble(textBox6.Text);
                tmp.DexScale = Convert.ToDouble(textBox7.Text);
                tmp.DexDiv = Convert.ToDouble(textBox8.Text);
                tmp.EARmScale = Convert.ToDouble(textBox9.Text);
                tmp.EARmDiv = Convert.ToDouble(textBox10.Text);
                tmp.AttScale = Convert.ToDouble(textBox11.Text);
                tmp.AttDiv = Convert.ToDouble(textBox12.Text);
        
                return tmp;
            }
            catch
            { }
            return new EASweepGraphModel();
        }
        public void SetParamter(EASweepGraphModel tmp)
        {
            try
            {
                textBox1.Text = tmp.VfScale.ToString();
                textBox2.Text = tmp.VfDiv.ToString();
                textBox3.Text = tmp.EACurScale.ToString();
                textBox4.Text = tmp.EACurDiv.ToString();
                textBox5.Text = tmp.PoScale.ToString();
                textBox6.Text = tmp.PoDiv.ToString();
                textBox7.Text = tmp.DexScale.ToString();
                textBox8.Text = tmp.DexDiv.ToString();
                textBox9.Text = tmp.EARmScale.ToString();
                textBox10.Text = tmp.EARmDiv.ToString();
                textBox11.Text = tmp.AttScale.ToString();
                textBox12.Text = tmp.AttDiv.ToString();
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
