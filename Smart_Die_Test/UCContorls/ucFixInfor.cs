using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Smart_Die_Test.SubForm;

namespace Smart_Die_Test
{
    public enum eFishBoneFunType//Brain 20250602
    {
        Load,
        UnLoad,
    }
    public partial class ucFixInfor : UserControl
    {
        private bool _FixtureEnableUse = false;
        /// <summary>
        /// 鱼骨夹具的启用
        /// </summary>
        public bool FixtureEnableUse 
        { 
            get 
            { 
                return cbx_Select.Checked;
            } 
            set
            {
                _FixtureEnableUse = value; 
                try
                {
                    cbx_Select.Checked = value;
                }
                catch { }
            } 
        }
        /// <summary>
        /// 圆孔定位是否都已经完成识别和计算所有的槽位位置
        /// </summary>
        public bool IsAllVisionOver = false;
        public eFishBoneFunType FishBoneFunType = eFishBoneFunType.Load;
        public List<FixtureDieInfor> fixtureDieInfors = new List<FixtureDieInfor>();
        List<Label> lstlab = new List<Label>();
        public int SideCount = 5;
        Point StartPoint = new Point(21, 1);
        public ucFixInfor()
        {
            InitializeComponent();
            
        }
        private void ucFixInfor_Load(object sender, EventArgs e)
        {
            InitialUI(SideCount);
        }
        public void InitialUI(int _SideCount=5)
        {
            try
            {
                fixtureDieInfors.Clear();
                lstlab.Clear();
                panel1.Controls.Clear();
                SideCount = _SideCount;
                int w = (panel1.Width - 20) / SideCount;
                int h = (panel1.Height - 5) / 2;
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < SideCount; j++)
                    {
                        //CustomToolTip custom = new CustomToolTip();
                        Label lb = new Label();
                        lb.Parent = panel1;
                        lb.Size = new Size(w - 3, h - 3);
                        lb.Font = new System.Drawing.Font("宋体", h * 0.3f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
                        lb.ForeColor = System.Drawing.Color.Black;
                        lb.TextAlign = ContentAlignment.MiddleCenter;

                        if (i == 0)
                        {
                            lb.Location = new Point(5 + w * j, 5);
                            lb.Text = ((SideCount + j + 1) + "," + 1).ToString();
                            lb.Tag = (SideCount + j + 1) + "," + 1;
                            fixtureDieInfors.Add(new FixtureDieInfor() { SlotNum = (SideCount + j + 1), RowIndex = 1, ColIndex = (SideCount + j), NeedTest = false, IsPick_Place = false }); ;
                            //custom.SetContent($"SlotNum:{fixtureDieInfors[fixtureDieInfors.Count - 1].SlotNum}");
                            //custom.SetToolTip(lb, $"FishBoneIndex={fixtureDieInfors[fixtureDieInfors.Count - 1].FixtureIndex}");
                        }
                        else
                        {
                            lb.Location = new Point(5 + w * j, h + 5);
                            lb.Text = ((SideCount - j) + "," + 0).ToString();
                            lb.Tag = (SideCount - j) + "," + 0;
                            fixtureDieInfors.Add(new FixtureDieInfor() { SlotNum = SideCount - j, RowIndex = 0, ColIndex = SideCount - j - 1, NeedTest = false, IsPick_Place = false });
                            //custom.SetContent($"SlotNum:{fixtureDieInfors[fixtureDieInfors.Count - 1].SlotNum}");
                            //custom.SetToolTip(lb, $"FishBoneIndex={fixtureDieInfors[fixtureDieInfors.Count - 1].FixtureIndex}");
                        }
                        lb.Visible = true;
                        lb.BackColor = Color.Gray;

                        lstlab.Add(lb);
                        lb.Click += Lb_Click;
                    }
                }

                // 按照SlotNum从小到大排序为的是取料从1-5,6-10  zxf 20241125
                fixtureDieInfors.Sort((x, y) =>
                {
                    if (x.SlotNum < y.SlotNum)
                    {
                        return -1;
                    }
                    else
                    {
                        if (x.SlotNum == y.SlotNum)
                            return 0;
                        else return 1;
                    }
                });
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"鱼骨界面显示异常InitialUI: {ex.ToString()}", $"Fishbone interface displays abnormal InitialUI: {ex.ToString()}", Color.Red);
            }

        }
        private void Lb_Click(object sender, EventArgs e)
        {
            Label tmp = (Label)sender;
            if (tmp.BackColor == Color.Gray)
            {
                tmp.BackColor =  Color.Blue;
                try
                {
                    string Row = tmp.Tag.ToString().Trim().Split(',')[1];
                    string Col = tmp.Tag.ToString().Trim().Split(',')[0];
                    fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = true; 
                    fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).IsPick_Place = false;
                }
                catch { }
            }
            else
            {
                tmp.BackColor = Color.Gray;
                try
                {
                    string Row = tmp.Tag.ToString().Trim().Split(',')[1];
                    string Col = tmp.Tag.ToString().Trim().Split(',')[0];
                    fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = false;
                    fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).IsPick_Place = true;
                }
                catch { }
            }
        }
        private void chkbtn_StatusChange_CheckedChanged(object sender, EventArgs e)
        {
            bool on = chkbtn_StatusChange.Checked;
            try
            {
                if (on)
                {
                    chkbtn_StatusChange.BackColor = Color.Blue;
                    for (int i = 0; i < lstlab.Count; i++)
                    {
                        lstlab[i].BackColor = Color.Blue;
                        string Row = lstlab[i].Tag.ToString().Trim().Split(',')[1];
                        string Col = lstlab[i].Tag.ToString().Trim().Split(',')[0];
                        fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = true;
                        fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).IsPick_Place = false;
                    }
                }
                else
                {
                    chkbtn_StatusChange.BackColor = Color.Gray;
                    for (int i = 0; i < lstlab.Count; i++)
                    {
                        lstlab[i].BackColor = Color.Gray;
                        try
                        {
                            string Row = lstlab[i].Tag.ToString().Trim().Split(',')[1];
                            string Col = lstlab[i].Tag.ToString().Trim().Split(',')[0];
                            fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = false;
                            fixtureDieInfors.Find(t => t.RowIndex.ToString() == Row && (t.ColIndex + 1).ToString() == Col).IsPick_Place = true;
                        }
                        catch { }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"鱼骨界面显示异常chkbtn_StatusChange_CheckedChanged: {ex.ToString()}", $"Fishbone interface displays abnormal chkbtn_StatusChange_CheckedChanged: {ex.ToString()}", Color.Red);
            }

        }
        /// <summary>
        /// 更新指定Die的信息
        /// </summary>
        /// <param name="RowIndex"></param>
        /// <param name="ColIndex"></param>
        /// <param name="Status"></param>
        /// <param name="SetColor"></param>
        /// <param name="BinName"></param>
        /// <returns></returns>
        public bool UpDateDieStatusByRowCol(int RowIndex, int ColIndex,bool Status, Color SetColor )
        {
            try
            {
                var tmp = fixtureDieInfors.Find(t => t.ColIndex==ColIndex &&t.RowIndex==RowIndex);
                lstlab.Find(t => t.Tag.ToString() == $"{ColIndex + 1},{RowIndex}").BackColor = SetColor;
                //如果识别失败，或者 取料成功 或者 取料失败 都认为i这个料做完，可以给螺丝状态使用
                ColorType colorType = ColorType.Green;
                ColorType colorType1 = ColorType.Orange;
                ColorType colorType2 = ColorType.Purple;
                ColorType colorType3 = ColorType.Red;

                Color color1 = Color.FromArgb((int)colorType);
                Color color2 = Color.FromArgb((int)colorType1);
                Color color3 = Color.FromArgb((int)colorType2);
                Color color4 = Color.FromArgb((int)colorType3);

                if (SetColor == color1 || SetColor == color2 || SetColor == color3|| SetColor == color4)
                {
                    if (tmp != null) tmp.IsPick_Place = true;
                }
                if (SetColor == Color.Green || SetColor == Color.Red)
                { 
                    if (tmp != null) tmp.IsPick_Place = true;
                }
                if (tmp != null) tmp.NeedTest = Status;
                return true;
            }
            catch
            { }
            return true;
        }
        /// <summary>
        /// 获取指定Die 是否启用
        /// </summary>
        /// <param name="RowIndex"></param>
        /// <param name="ColIndex"></param>
        /// <returns></returns>
        public bool GetDieTestStatusByRowCol(int RowIndex, int ColIndex)
        {
            try
            {
                var tmp = fixtureDieInfors.Find(t => t.ColIndex == ColIndex && t.RowIndex == RowIndex);
                return tmp.NeedTest;
            }
            catch
            { }
            return false;
        }     
        /// <summary>
        /// 获取可以用的Die的行列
        /// </summary>
        /// <param name="RowIndex">0,1</param>
        /// <param name="ColIndex">1 to SideCount</param>
        /// <returns></returns>
        public bool GetFixCanUsdDieStatus(ref int RowIndex, ref int ColIndex)
        {
            try
            {
                var tmp = fixtureDieInfors.Find(t => t.NeedTest == true);
                if (tmp == null) return false;
                tmp.NeedTest = false;
                RowIndex = tmp.RowIndex;
                ColIndex = tmp.ColIndex;
                return true;
            }
            catch
            { }
            return false;
        }   
 
        /// <summary>
        /// 更新夹具是否需要使用
        /// </summary>
        /// <param name="on"></param>
        public void UpdateFixChooseStatus(bool on)
        {
            try
            {
                cbx_Select.Checked = on;
                FixtureEnableUse = on;
            }
            catch (Exception)
            {

            }  

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                FixtureEnableUse = cbx_Select.Checked;

            }
            catch (Exception)
            {

            }    
        }     

        //public void UndateSate(string color)
        //{
        //    if (!this.IsHandleCreated || this == null)
        //    { return; }
        //    if (color.ToUpper() == "RED")
        //    {
        //        this.BeginInvoke(new Action(() => { pbStatus.Image = global::Smart_Die_Test.Properties.Resources.red1; }));
        //    }
        //    if (color.ToUpper() == "GRAY")
        //    {
        //        this.BeginInvoke(new Action(() => { pbStatus.Image = global::Smart_Die_Test.Properties.Resources.gray1; }));
        //    }
        //    if (color.ToUpper() == "GREEN")
        //    {
        //        this.BeginInvoke(new Action(() => { pbStatus.Image = global::Smart_Die_Test.Properties.Resources.green1; }));
        //    }
        //    Refresh();
        //}
    }

    public class FixtureDieInfor
    {
        public int SlotNum { set; get; }
        public int RowIndex { set; get; }
        public int ColIndex { set; get; }
        public double DiePosX { set; get; }
        public double DiePosY { set; get; }
        public double DiePosθ { set; get; }
        public double HieghtZ { get; set; }
        public bool NeedTest { set; get; }
        public bool IsPick_Place { set; get; }
        public int FixtureIndex { set; get; }
        public string FishBoneBarcode { set; get; }
        /// <summary>
        /// 松前测高记录
        /// </summary>
        public string HightMeasure1 { get; set; }
        /// <summary>
        /// 松后测高记录
        /// </summary>
        public string HightMeasure2 { get; set; }
        ///// <summary>
        ///// 紧后测高记录
        ///// </summary>
        //public string HightMeasure3 { get; set; }

    }
}
