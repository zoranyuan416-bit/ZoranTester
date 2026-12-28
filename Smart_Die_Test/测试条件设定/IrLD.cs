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
    public partial class IrLD : UserControl
    {
        public IrLD()
        {
            InitializeComponent();
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public IrLDParamter GetParamter()
        {
            try
            {
                IrLDParamter tmp = new IrLDParamter();
                tmp.IrRange = Convert.ToDouble(comboBox1.Text);
                tmp.VrRange = Convert.ToDouble(comboBox2.Text);
                tmp.VrLevel = Convert.ToDouble(textBox3.Text);
                tmp.WaitTime = Convert.ToDouble(textBox4.Text);
                return tmp;
            }
            catch
            { }
            return new IrLDParamter();
        }
        public void SetParamter(IrLDParamter tmp)
        {
            try
            {

                comboBox1.Text = tmp.IrRange.ToString();
                comboBox2.Text = tmp.VrRange.ToString();
                textBox3.Text = tmp.VrLevel.ToString();
                textBox4.Text = tmp.WaitTime.ToString();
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
