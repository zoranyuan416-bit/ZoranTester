using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class ucAllSheet : UserControl
    {
        public ucAllSheet()
        {
            InitializeComponent();
            ucSheetNew1.NameIndex = 1;
            ucSheetNew2.NameIndex = 2;
            ucSheetNew3.NameIndex = 3;
            ucSheetNew4.NameIndex = 4;
        }

        public void SetAllSheetInformation(AllSheetInformation _AllSheetInformation)
        {
            if (_AllSheetInformation == null) return;

            try
            {
                txtXPitch1.Text = _AllSheetInformation.SheetInfor1.AreaInfor1.XPitch.ToString();
                txtYPitch1.Text = _AllSheetInformation.SheetInfor1.AreaInfor1.YPitch.ToString();
                txtXMaxCount1.Text = _AllSheetInformation.SheetInfor1.AreaInfor1.XMaxCount.ToString();
                txtYMaxCount1.Text = _AllSheetInformation.SheetInfor1.AreaInfor1.YMaxCount.ToString();
                ucSheetNew1.eachSheetInforNew = _AllSheetInformation.SheetInfor1;
                ucSheetNew1.SetEachSheetInforNew(_AllSheetInformation.SheetInfor1);
                ucSheetNew1.RowCount = _AllSheetInformation.SheetInfor1.AreaInfor1.XMaxCount;
                ucSheetNew1.ColCount = _AllSheetInformation.SheetInfor1.AreaInfor1.YMaxCount;
                ucSheetNew1.Intial();
            }
            catch (Exception EXP)
            { }
            try
            {
                txtXPitch2.Text = _AllSheetInformation.SheetInfor2.AreaInfor1.XPitch.ToString();
                txtYPitch2.Text = _AllSheetInformation.SheetInfor2.AreaInfor1.YPitch.ToString();
                txtXMaxCount2.Text = _AllSheetInformation.SheetInfor2.AreaInfor1.XMaxCount.ToString();
                txtYMaxCount2.Text = _AllSheetInformation.SheetInfor2.AreaInfor1.YMaxCount.ToString();
                ucSheetNew2.eachSheetInforNew = _AllSheetInformation.SheetInfor2;
                ucSheetNew2.SetEachSheetInforNew(_AllSheetInformation.SheetInfor2);
                ucSheetNew2.RowCount = _AllSheetInformation.SheetInfor2.AreaInfor1.XMaxCount;
                ucSheetNew2.ColCount = _AllSheetInformation.SheetInfor2.AreaInfor1.YMaxCount;
                ucSheetNew2.Intial();
            }
            catch
            { }
            try
            {
                txtXPitch3.Text = _AllSheetInformation.SheetInfor3.AreaInfor1.XPitch.ToString();
                txtYPitch3.Text = _AllSheetInformation.SheetInfor3.AreaInfor1.YPitch.ToString();
                txtXMaxCount3.Text = _AllSheetInformation.SheetInfor3.AreaInfor1.XMaxCount.ToString();
                txtYMaxCount3.Text = _AllSheetInformation.SheetInfor3.AreaInfor1.YMaxCount.ToString();
                ucSheetNew3.eachSheetInforNew = _AllSheetInformation.SheetInfor3;
                ucSheetNew3.SetEachSheetInforNew(_AllSheetInformation.SheetInfor3);
                ucSheetNew3.RowCount = _AllSheetInformation.SheetInfor3.AreaInfor1.XMaxCount;
                ucSheetNew3.ColCount = _AllSheetInformation.SheetInfor3.AreaInfor1.YMaxCount;
                ucSheetNew3.Intial();
            }
            catch
            { }
            try
            {
                txtXPitch4.Text = _AllSheetInformation.SheetInfor4.AreaInfor1.XPitch.ToString();
                txtYPitch4.Text = _AllSheetInformation.SheetInfor4.AreaInfor1.YPitch.ToString();
                txtXMaxCount4.Text = _AllSheetInformation.SheetInfor4.AreaInfor1.XMaxCount.ToString();
                txtYMaxCount4.Text = _AllSheetInformation.SheetInfor4.AreaInfor1.YMaxCount.ToString();
                ucSheetNew4.eachSheetInforNew = _AllSheetInformation.SheetInfor4;

                ucSheetNew4.SetEachSheetInforNew(_AllSheetInformation.SheetInfor4);
                ucSheetNew4.RowCount = _AllSheetInformation.SheetInfor4.AreaInfor1.XMaxCount;
                ucSheetNew4.ColCount = _AllSheetInformation.SheetInfor4.AreaInfor1.YMaxCount;
                ucSheetNew4.Intial();

            }
            catch
            { }
        }

        public bool IsStorageConfigOK()
        {
            if (ucSheetNew1.IsRectStorageOk() == false)
            {
                MyMessageBox.Show("Sheet1 收纳配置区域异常！");
                return false;
            }
            if (ucSheetNew2.IsRectStorageOk() == false)
            {
                MyMessageBox.Show("Sheet2 收纳配置区域异常！");
                return false;
            }
            if (ucSheetNew3.IsRectStorageOk() == false)
            {
                MyMessageBox.Show("Sheet3 收纳配置区域异常！");
                return false;
            }
            if (ucSheetNew4.IsRectStorageOk() == false)
            {
                MyMessageBox.Show("Sheet4 收纳配置区域异常！");
                return false;
            }
            return true;
        }
        public AllSheetInformation GetAllSheetInformation()
        {
            AllSheetInformation Tmp = new AllSheetInformation();
            try
            {
                Tmp.SheetInfor1 = ucSheetNew1.GetEachAreaInforNew();
                Tmp.SheetInfor1.AreaInfor1.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor1.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor1.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor1.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);


                Tmp.SheetInfor1.AreaInfor2.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor2.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor2.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor2.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);



                Tmp.SheetInfor1.AreaInfor3.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor3.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor3.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor3.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);



                Tmp.SheetInfor1.AreaInfor4.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor4.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor4.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor4.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);



                Tmp.SheetInfor1.AreaInfor5.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor5.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor5.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor5.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);



                Tmp.SheetInfor1.AreaInfor6.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor6.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor6.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor6.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);


                Tmp.SheetInfor1.AreaInfor7.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor7.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor7.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor7.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);

                Tmp.SheetInfor1.AreaInfor8.XPitch = Convert.ToDouble(txtXPitch1.Text);
                Tmp.SheetInfor1.AreaInfor8.YPitch = Convert.ToDouble(txtYPitch1.Text);
                Tmp.SheetInfor1.AreaInfor8.XMaxCount = Convert.ToInt32(txtXMaxCount1.Text);
                Tmp.SheetInfor1.AreaInfor8.YMaxCount = Convert.ToInt32(txtYMaxCount1.Text);
            }
            catch
            { }
            try
            {
                Tmp.SheetInfor2 = ucSheetNew2.GetEachAreaInforNew();
                Tmp.SheetInfor2.AreaInfor1.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor1.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor1.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor1.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);


                Tmp.SheetInfor2.AreaInfor2.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor2.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor2.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor2.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);



                Tmp.SheetInfor2.AreaInfor3.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor3.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor3.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor3.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);



                Tmp.SheetInfor2.AreaInfor4.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor4.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor4.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor4.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);



                Tmp.SheetInfor2.AreaInfor5.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor5.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor5.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor5.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);



                Tmp.SheetInfor2.AreaInfor6.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor6.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor6.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor6.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);


                Tmp.SheetInfor2.AreaInfor7.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor7.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor7.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor7.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);

                Tmp.SheetInfor2.AreaInfor8.XPitch = Convert.ToDouble(txtXPitch2.Text);
                Tmp.SheetInfor2.AreaInfor8.YPitch = Convert.ToDouble(txtYPitch2.Text);
                Tmp.SheetInfor2.AreaInfor8.XMaxCount = Convert.ToInt32(txtXMaxCount2.Text);
                Tmp.SheetInfor2.AreaInfor8.YMaxCount = Convert.ToInt32(txtYMaxCount2.Text);
            }
            catch
            { }
            try
            {
                Tmp.SheetInfor3 = ucSheetNew3.GetEachAreaInforNew();
                Tmp.SheetInfor3.AreaInfor1.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor1.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor1.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor1.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);


                Tmp.SheetInfor3.AreaInfor2.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor2.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor2.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor2.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);



                Tmp.SheetInfor3.AreaInfor3.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor3.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor3.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor3.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);



                Tmp.SheetInfor3.AreaInfor4.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor4.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor4.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor4.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);



                Tmp.SheetInfor3.AreaInfor5.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor5.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor5.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor5.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);



                Tmp.SheetInfor3.AreaInfor6.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor6.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor6.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor6.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);


                Tmp.SheetInfor3.AreaInfor7.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor7.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor7.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor7.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);

                Tmp.SheetInfor3.AreaInfor8.XPitch = Convert.ToDouble(txtXPitch3.Text);
                Tmp.SheetInfor3.AreaInfor8.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor3.AreaInfor8.XMaxCount = Convert.ToInt32(txtXMaxCount3.Text);
                Tmp.SheetInfor3.AreaInfor8.YMaxCount = Convert.ToInt32(txtYMaxCount3.Text);
            }
            catch
            { }
            try
            {
                Tmp.SheetInfor4 = ucSheetNew4.GetEachAreaInforNew();
                Tmp.SheetInfor4.AreaInfor1.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor1.YPitch = Convert.ToDouble(txtYPitch4.Text);
                Tmp.SheetInfor4.AreaInfor1.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor1.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);


                Tmp.SheetInfor4.AreaInfor2.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor2.YPitch = Convert.ToDouble(txtYPitch4.Text);
                Tmp.SheetInfor4.AreaInfor2.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor2.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);



                Tmp.SheetInfor4.AreaInfor3.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor3.YPitch = Convert.ToDouble(txtYPitch4.Text);
                Tmp.SheetInfor4.AreaInfor3.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor3.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);



                Tmp.SheetInfor4.AreaInfor4.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor4.YPitch = Convert.ToDouble(txtYPitch4.Text);
                Tmp.SheetInfor4.AreaInfor4.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor4.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);



                Tmp.SheetInfor4.AreaInfor5.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor5.YPitch = Convert.ToDouble(txtYPitch4.Text);
                Tmp.SheetInfor4.AreaInfor5.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor5.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);



                Tmp.SheetInfor4.AreaInfor6.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor6.YPitch = Convert.ToDouble(txtYPitch4.Text);
                Tmp.SheetInfor4.AreaInfor6.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor6.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);


                Tmp.SheetInfor4.AreaInfor7.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor7.YPitch = Convert.ToDouble(txtYPitch4.Text);
                Tmp.SheetInfor4.AreaInfor7.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor7.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);

                Tmp.SheetInfor4.AreaInfor8.XPitch = Convert.ToDouble(txtXPitch4.Text);
                Tmp.SheetInfor4.AreaInfor8.YPitch = Convert.ToDouble(txtYPitch3.Text);
                Tmp.SheetInfor4.AreaInfor8.XMaxCount = Convert.ToInt32(txtXMaxCount4.Text);
                Tmp.SheetInfor4.AreaInfor8.YMaxCount = Convert.ToInt32(txtYMaxCount4.Text);
            }
            catch
            { }
            return Tmp;
        }

        int curIndexTab = 0;
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (curIndexTab == 0 && tabControl1.SelectedIndex != 0)
                {
                    SetAllSheetInformation(GetAllSheetInformation());
                }
                curIndexTab = tabControl1.SelectedIndex;
            }
            catch (Exception ex)
            {
                MyMessageBox.Show(ex.Message);
            }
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
