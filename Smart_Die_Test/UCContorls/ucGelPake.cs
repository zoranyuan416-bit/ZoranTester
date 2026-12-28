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
    /// <summary>
    /// 华夫盒 // zxf 20241206
    /// </summary>
    public partial class ucGelPake : UserControl
    {
        public bool IsLoad { get; set; }

        public bool IsNgBox { get; set; } = false;
        public int IdxBox { get; set; } = 1;

        public  int _rowNum = 6;
        public  int _colNum = 6;
        private bool _FixtureEnableUse = false;
        public bool FixtureEnableUse { get { return cbx_Select.Checked; } set { _FixtureEnableUse = value; } }
        public List<FixtureDieInfor> fixtureDieInfors = new List<FixtureDieInfor>();
        #region 提前创建好label防止GDI增长
        List<Label> _lstlab = new List<Label>();
        #endregion

        public ucGelPake()
        {
            InitializeComponent();
            for (int i = 0; i < 36; i++)
            {
                _lstlab.Add(new Label { Name = $"Lable{i}" });
            }
        }

        private void ucGelPake_Load(object sender, EventArgs e)
        {
            InitialUI(_rowNum, _colNum);
        }




        public void InitialUI(int RowNum=6, int ColNum = 6)
        {
            _rowNum = RowNum;
            _colNum = ColNum;

            fixtureDieInfors.Clear();
            tableLayoutPanel1.Controls.Clear();
            for (int i = 0; i < _rowNum; i++)
            {
                for (int j = 0; j < _colNum; j++)
                {
                    int labelIndex = i * _colNum + j;

                    string strIdx = $"{i + 1},{j + 1}";
                    _lstlab[labelIndex].Text = strIdx;
                    _lstlab[labelIndex].Tag = strIdx;
                    _lstlab[labelIndex].BackColor = System.Drawing.Color.Gray;
                    _lstlab[labelIndex].Dock = System.Windows.Forms.DockStyle.Fill;
                    _lstlab[labelIndex].Location = new System.Drawing.Point(3, 3);
                    _lstlab[labelIndex].Margin = new System.Windows.Forms.Padding(3);
                    _lstlab[labelIndex].TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                    _lstlab[labelIndex].Click-= label1_Click;
                    _lstlab[labelIndex].Click += label1_Click;
                    if (j == 0)
                    {
                        ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
                        System.Windows.Forms.ToolStripMenuItem AllSelect = new ToolStripMenuItem();
                        System.Windows.Forms.ToolStripMenuItem AllNoSelect = new ToolStripMenuItem();
                        AllSelect.Name = "AllSelect";
                        AllSelect.Size = new System.Drawing.Size(136, 22);
                        AllSelect.Text = $"{i+1}:AllSelect";
                        AllSelect.Click += new System.EventHandler(AllSelectToolStripMenuItem_Click);

                        AllNoSelect.Name = "AllNoSelect";
                        AllNoSelect.Size = new System.Drawing.Size(136, 22);
                        AllNoSelect.Text = $"{i + 1}:AllNoSelect";
                        AllNoSelect.Click += new System.EventHandler(AllSelectToolStripMenuItem_Click);
                        contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {AllSelect, AllNoSelect});
                        _lstlab[labelIndex].ContextMenuStrip = contextMenuStrip;
                    }
                    this.tableLayoutPanel1.Controls.Add(_lstlab[labelIndex], j, i);
                    fixtureDieInfors.Add(new FixtureDieInfor() { SlotNum = _rowNum * i + j, RowIndex = i, ColIndex = j, NeedTest = false });
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Label tmp = (Label)sender;
            if (tmp.BackColor == Color.Gray)
            {
                tmp.BackColor =  Color.Blue;
                try
                {
                    string Row = tmp.Tag.ToString().Trim().Split(',')[0];
                    string Col = tmp.Tag.ToString().Trim().Split(',')[1];
                    fixtureDieInfors.Find(t => (t.RowIndex+1).ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = true; // zxf 20241202
                }
                catch { }
            }
            else
            {
                tmp.BackColor = Color.Gray;
                try
                {
                    string Row = tmp.Tag.ToString().Trim().Split(',')[0];
                    string Col = tmp.Tag.ToString().Trim().Split(',')[1];
                    fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = false; // zxf 20241202
                }
                catch { }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            FixtureEnableUse = cbx_Select.Checked;
        }

        private void chkbtn_StatusChange_CheckedChanged(object sender, EventArgs e)
        {
            bool on = chkbtn_StatusChange.Checked;
            if (on)
            {
                chkbtn_StatusChange.BackColor = Color.Blue;
                for (int i = 0; i < _lstlab.Count; i++)
                {
                    _lstlab[i].BackColor = Color.Blue;
                    string Row = _lstlab[i].Tag.ToString().Trim().Split(',')[0];
                    string Col = _lstlab[i].Tag.ToString().Trim().Split(',')[1];
                    var instance = fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col);
                    if (instance!=null)
                    {
                        fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = true;
                    }
                }
            }
            else
            {
                chkbtn_StatusChange.BackColor = Color.Gray;
                for (int i = 0; i < _lstlab.Count; i++)
                {
                    _lstlab[i].BackColor = Color.Gray;
                    try
                    {
                        string Row = _lstlab[i].Tag.ToString().Trim().Split(',')[0];
                        string Col = _lstlab[i].Tag.ToString().Trim().Split(',')[1];
                        fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = false;
                        var instance = fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col);
                        if (instance != null)
                        {
                            fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = false;
                        }
                    }
                    catch { }
                }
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
        public bool UpDateDieStatusByRowCol(int RowIndex, int ColIndex, bool Status, Color SetColor, string BinName = "")
        {
            try
            {
                var tmp = fixtureDieInfors.Find(t => t.ColIndex == ColIndex && t.RowIndex == RowIndex);
                tmp.NeedTest = Status;
                _lstlab.Find(t => t.Tag.ToString() == $"{RowIndex + 1},{ColIndex + 1}").BackColor = SetColor;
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
        /// 获取可以用的Die
        /// </summary>
        /// <param name="RowIndex">0,1</param>
        /// <param name="ColIndex">1 to SideCount</param>
        /// <returns></returns>
        public bool GetFixCanUsdDieStatus(ref int RowIndex, ref int ColIndex)
        {
            try
            {
                var tmp = fixtureDieInfors.Find(t => t.NeedTest == true);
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
            cbx_Select.Checked = on;
            FixtureEnableUse = on;
        }

        /// <summary>
        /// 设置上料华夫盒坐标
        /// </summary>
        /// <param name="areaSetting"></param>
        /// <returns></returns>
        public bool SetLoadHafflePackPos(cSingleAearSetting areaSetting)
        {
            double initR = GlobalTool.SysIni.BlueTapLoadInitR;
            double rotateR = GlobalTool.SysIni.BlueTapLoadRotateR;
            for (int i = 0; i < _rowNum; i++)
            {
                for (int j = 0; j < _colNum; j++)
                {
                    int idx = i * _colNum + j;
                    fixtureDieInfors[idx].DiePosX = -areaSetting.ColPith * j + areaSetting.StartColPos;
                    fixtureDieInfors[idx].DiePosY = -areaSetting.RowPitch * i + areaSetting.StartRowPos;
                    fixtureDieInfors[idx].DiePosθ = initR;
                    fixtureDieInfors[idx].HieghtZ = areaSetting.HeightZ;
                }
            }

            return true;
        }

        /// <summary>
        /// 设置上料华夫盒坐标
        /// </summary>
        /// <param name="areaSetting"></param>
        /// <returns></returns>
        public bool SetUnloadHafflePackPos(cSingleAearSetting areaSetting)
        {
            double initR = GlobalTool.SysIni.UnLoadInitialθ_WafflePack;
            double rotateR = GlobalTool.SysIni.UnLoadRotateθ_WafflePack;
            for (int i = 0; i < _rowNum; i++)
            {
                for (int j = 0; j < _colNum; j++)
                {
                    int idx = i * _colNum + j;
                    fixtureDieInfors[idx].DiePosX = -areaSetting.ColPith * j + areaSetting.StartColPos;
                    fixtureDieInfors[idx].DiePosY = -areaSetting.RowPitch * i + areaSetting.StartRowPos;
                    fixtureDieInfors[idx].DiePosθ = initR;
                    fixtureDieInfors[idx].HieghtZ = areaSetting.HeightZ;
                }
            }

            return true;
        }

      

        public void UpdateBoxInfo(bool isNgBox, int idxBox)
        {
            IsNgBox = isNgBox;
            IdxBox = idxBox;
            label_Name.Text = IsNgBox ? $"NgBox{IdxBox}" : $"Box{IdxBox}";
            label_Name.BackColor = IsNgBox ? Color.Red : Color.White;
        }

        private void AllSelectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string Cmd = ((ToolStripMenuItem)sender).Text;
            string CmdRow = Cmd.Split(':')[0];
            string DelCmd = Cmd.Split(':')[1];
            if (DelCmd == "AllSelect")
            {
                for (int i = 0; i < _lstlab.Count; i++)
                {
                   
                    string Row = _lstlab[i].Tag.ToString().Trim().Split(',')[0];
                    string Col = _lstlab[i].Tag.ToString().Trim().Split(',')[1];
                    if (CmdRow != Row) continue;
                    _lstlab[i].BackColor =  Color.Blue;
                    var instance = fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col);
                    if (instance!=null)
                    {
                        fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = true;
                    }
                }
            }
            if (DelCmd == "AllNoSelect")
            {
                for (int i = 0; i < _lstlab.Count; i++)
                {                    
                    string Row = _lstlab[i].Tag.ToString().Trim().Split(',')[0];
                    string Col = _lstlab[i].Tag.ToString().Trim().Split(',')[1];
                    if (CmdRow != Row) continue;
                    _lstlab[i].BackColor =  Color.Gray;
                    var instance = fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col);
                    if (instance != null)
                    {
                        fixtureDieInfors.Find(t => (t.RowIndex + 1).ToString() == Row && (t.ColIndex + 1).ToString() == Col).NeedTest = false;
                    }
                }
            }

        }
    }
}
