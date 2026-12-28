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
    public partial class VfLD : UserControl
    {
        public VfLD()
        {
            InitializeComponent();
        }
        public string lbText { set { if (value != null) label1.Text = value; } get { return label1.Text; } }
        public VfLDParamter GetParamter()
        {
            try
            {
                VfLDParamter tmp = new VfLDParamter();
                tmp.IfRange = Convert.ToDouble(tbx_RangeI.Text);
                tmp.VfRange = Convert.ToDouble(cbb_VfRange.Text);
                tmp.IfLevel = Convert.ToDouble(tbx_IfDrive.Text);
                tmp.LimitV = Convert.ToDouble(tbx_VfLim.Text);
                tmp.WaitTime = Convert.ToDouble(tbx_WaitTime.Text);
                tmp.OpenLim = Convert.ToDouble(tbx_OpenLim.Text);
                tmp.ShortLim = Convert.ToDouble(tbx_ShortLim.Text);

                return tmp;
            }
            catch
            { }
            return new VfLDParamter();
        }
        public void SetParamter(VfLDParamter tmp)
        {
            try
            {
                tbx_RangeI.Text = tmp.IfRange.ToString();
                cbb_VfRange.Text = tmp.VfRange.ToString();
                tbx_IfDrive.Text = tmp.IfLevel.ToString();
                tbx_WaitTime.Text = tmp.WaitTime.ToString();
                tbx_VfLim.Text=tmp.LimitV.ToString();
                tbx_OpenLim.Text = tmp.OpenLim.ToString();
                tbx_ShortLim.Text = tmp.ShortLim.ToString();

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
