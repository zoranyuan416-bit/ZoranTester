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
    public partial class LMTVrLD : UserControl
    {
        public LMTVrLD()
        {
            InitializeComponent();
        }

        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public LMTVrLDParamter GetParamter()
        {
            try
            {
                LMTVrLDParamter tmp = new LMTVrLDParamter();
                tmp.VrDcLim = Convert.ToDouble(txtVrDCLim.Text);
                tmp.VrRange = Convert.ToDouble(cbVrRange.Text);
                tmp.VrStartLevel = Convert.ToDouble(txtStartLev.Text);
                tmp.IrLimit = Convert.ToDouble(txtIrLimit.Text);
                tmp.VrStepLevel = Convert.ToDouble(txtStepLev.Text);
                tmp.VrEndLevel = Convert.ToDouble(txtStopLev.Text);
                tmp.WaitTime = Convert.ToInt32(txtWaitTime.Text);
                return tmp;
            }
            catch
            { }
            return new LMTVrLDParamter();
        }
        public void SetParamter(LMTVrLDParamter tmp)
        {
            try
            {

                txtVrDCLim.Text = tmp.VrDcLim.ToString();
                cbVrRange.Text = tmp.VrRange.ToString();
                txtStartLev.Text = tmp.VrStartLevel.ToString();
                txtStopLev.Text = tmp.VrEndLevel.ToString();
                txtStepLev.Text = tmp.VrStepLevel.ToString();
                txtIrLimit.Text = tmp.IrLimit.ToString();
                txtWaitTime.Text = tmp.WaitTime.ToString();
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
