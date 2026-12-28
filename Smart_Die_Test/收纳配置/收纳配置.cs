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
    public partial class 收纳配置 : Form
    {
        public 收纳配置()
        {
            InitializeComponent();
        }
        private static 收纳配置 _instance;
        public static 收纳配置 Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new 收纳配置();

                return _instance;
            }
        }
        List<ucSheetSetting> Sheet1list = new List<ucSheetSetting>();
        List<ucSheetSetting> Sheet2list = new List<ucSheetSetting>();
        List<ucSheetSetting> Sheet3list = new List<ucSheetSetting>();
        List<ucSheetSetting> Sheet4list = new List<ucSheetSetting>();
        List<ucSheetSetting> GLPAKlist = new List<ucSheetSetting>();
        List<ucNGSheetSetting> GLPAKlist_NG = new List<ucNGSheetSetting>();
        List<ucSheetSetting> GLPAKlist_Load = new List<ucSheetSetting>();

        List<TextBox> cblist = new List<TextBox>();
        List<TextBox> cbGPLAKlist = new List<TextBox>();
        Dictionary<TextBox, string> StotageSettingTable = new Dictionary<TextBox, string>();

        public static List<TextBox> LstTxtBox = new List<TextBox>();
        public string unLoadCollectFilePath = "";
        public cAearSettingCollection _SheetAreaCollectIni = new cAearSettingCollection();

        private void 收纳配置_Load(object sender, EventArgs e)
        {
            tabControl1.TabPages.Remove(tabPage1);
            tabControl1.TabPages.Remove(tabPage2);
            tabControl1.TabPages.Remove(tabPage3);
            tabControl1.TabPages.Remove(tabPage4);
            tabControl1.TabPages.Remove(tabPage5);
            tabControl1.TabPages.Remove(tabPage7);
        }

        public void UpDataRankBin(object[] obj)
        {
            for (int i = 1; i < obj.Length; i++)
            {
                try
                {
                    LstTxtBox[i - 1].Text = obj[i].ToString();
                }
                catch
                { }
            }

        }
        public void UpDateUIToConfig()
        {
            _SheetAreaCollectIni._AllSheetInformation = ucAllSheet1.GetAllSheetInformation();
            try
            {
                _SheetAreaCollectIni.LstRankBinBingInfor.Clear();
                for (int i = 0; i < LstTxtBox.Count; i++)
                {
                    _SheetAreaCollectIni.LstRankBinBingInfor.Add(new RankBinBingInfor() { BinCode = LstTxtBox[i].Text, _RankName = "项目" + (i + 1).ToString() });
                }
            }
            catch
            { }

            _SheetAreaCollectIni.Sheet1AearSettingCollection.Clear();
            for (int i = 0; i < Sheet1list.Count; i++)
            {
                _SheetAreaCollectIni.Sheet1AearSettingCollection.Add(Sheet1list[i].GetParameter());
            }

            _SheetAreaCollectIni.Sheet2AearSettingCollection.Clear();
            for (int i = 0; i < Sheet2list.Count; i++)
            {
                _SheetAreaCollectIni.Sheet2AearSettingCollection.Add(Sheet2list[i].GetParameter());
            }

            _SheetAreaCollectIni.Sheet3AearSettingCollection.Clear();
            for (int i = 0; i < Sheet3list.Count; i++)
            {
                _SheetAreaCollectIni.Sheet3AearSettingCollection.Add(Sheet3list[i].GetParameter());
            }

            _SheetAreaCollectIni.Sheet4AearSettingCollection.Clear();
            for (int i = 0; i < Sheet4list.Count; i++)
            {
                _SheetAreaCollectIni.Sheet4AearSettingCollection.Add(Sheet4list[i].GetParameter());
            }

            _SheetAreaCollectIni.SheetAearSettingCollection_Unload.Clear();
            for (int i = 0; i < GLPAKlist.Count; i++)
            {
                _SheetAreaCollectIni.SheetAearSettingCollection_Unload.Add(GLPAKlist[i].GetParameter());
            }
            
            _SheetAreaCollectIni.SheetAearSettingCollection_NG.Clear();
            for (int i = 0; i < GLPAKlist_NG.Count; i++)
            {
                _SheetAreaCollectIni.SheetAearSettingCollection_NG.Add(GLPAKlist_NG[i].GetParameter());
            }
            
            _SheetAreaCollectIni.SheetAearSettingCollection_Load.Clear();
            for (int i = 0; i < GLPAKlist_Load.Count; i++)
            {
                _SheetAreaCollectIni.SheetAearSettingCollection_Load.Add(GLPAKlist_Load[i].GetParameter());
            }

            _SheetAreaCollectIni.StotageSetting.Clear();
            for (int i = 0; i < cblist.Count; i++)
            {
                if (i < 8)
                {
                    _SheetAreaCollectIni.StotageSetting.Add(new cStotageSetting() { SheetName = SheetName.Sheet1.ToString(), AreaName = "区域" + (i + 1).ToString(), RankName = cblist[i].Text });
                }
                if (i >= 8 && i < 16)
                    _SheetAreaCollectIni.StotageSetting.Add(new cStotageSetting() { SheetName = SheetName.Sheet2.ToString(), AreaName = "区域" + (i - 8 + 1).ToString(), RankName = cblist[i].Text });

                if (i >= 16 && i < 24)
                    _SheetAreaCollectIni.StotageSetting.Add(new cStotageSetting() { SheetName = SheetName.Sheet3.ToString(), AreaName = "区域" + (i - 16 + 1).ToString(), RankName = cblist[i].Text });

                if (i >= 24 && i < 32)
                    _SheetAreaCollectIni.StotageSetting.Add(new cStotageSetting() { SheetName = SheetName.Sheet4.ToString(), AreaName = "区域" + (i - 24 + 1).ToString(), RankName = cblist[i].Text });

            }
            for (int I = 0; I < GLPAKlist.Count; I++)
            {
                _SheetAreaCollectIni.StotageSetting.Add(new cStotageSetting() { SheetName = SheetName.GLPAK.ToString(), AreaName = "区域" + (I + 1).ToString(), RankName = cbGPLAKlist[I].Text });
            }
            for (int I = 0; I < GLPAKlist_NG.Count; I++)
            {
                _SheetAreaCollectIni.StotageSetting.Add(new cStotageSetting() { SheetName = SheetName.GLPAK.ToString(), AreaName = "区域" + (I + 1).ToString(), RankName = cbGPLAKlist[I].Text });
            }
            for (int I = 0; I < GLPAKlist_Load.Count; I++)
            {
                _SheetAreaCollectIni.StotageSetting.Add(new cStotageSetting() { SheetName = SheetName.GLPAK.ToString(), AreaName = "区域" + (I + 1).ToString(), RankName = cbGPLAKlist[I].Text });
            }
        }
        public void UpDateConfigToUI()
        {

            for (int i = 0; i < _SheetAreaCollectIni.Sheet1AearSettingCollection.Count; i++)
            {
                Sheet1list[i].SetParameter(_SheetAreaCollectIni.Sheet1AearSettingCollection[i]);
            }
            for (int i = 0; i < _SheetAreaCollectIni.Sheet2AearSettingCollection.Count; i++)
            {
                Sheet2list[i].SetParameter(_SheetAreaCollectIni.Sheet2AearSettingCollection[i]);
            }
            for (int i = 0; i < _SheetAreaCollectIni.Sheet3AearSettingCollection.Count; i++)
            {
                Sheet3list[i].SetParameter(_SheetAreaCollectIni.Sheet3AearSettingCollection[i]);
            }
            for (int i = 0; i < _SheetAreaCollectIni.Sheet4AearSettingCollection.Count; i++)
            {
                Sheet4list[i].SetParameter(_SheetAreaCollectIni.Sheet4AearSettingCollection[i]);
            }

            for (int i = 0; i < _SheetAreaCollectIni.SheetAearSettingCollection_Unload.Count; i++)
            {

                GLPAKlist[i].SetParameter(_SheetAreaCollectIni.SheetAearSettingCollection_Unload[i]);
            }
            
            for (int i = 0; i < _SheetAreaCollectIni.SheetAearSettingCollection_NG.Count; i++)
            {

                GLPAKlist_NG[i].SetParameter(_SheetAreaCollectIni.SheetAearSettingCollection_NG[i]);
            }
            
            for (int i = 0; i < _SheetAreaCollectIni.SheetAearSettingCollection_Load.Count; i++)
            {

                GLPAKlist_Load[i].SetParameter(_SheetAreaCollectIni.SheetAearSettingCollection_Load[i]);
            }

            for (int i = 0; i < _SheetAreaCollectIni.StotageSetting.Count; i++)
            {
                for (int j = 0; j < StotageSettingTable.Keys.ToArray().Length; j++)
                {
                    string tmp = _SheetAreaCollectIni.StotageSetting[i].SheetName + "_" + _SheetAreaCollectIni.StotageSetting[i].AreaName;
                    if (StotageSettingTable[StotageSettingTable.Keys.ToArray()[j]] == tmp)
                    {
                        if (GlobalTool.SysIni.IsInstallGelPak == false)
                        {
                            if (_SheetAreaCollectIni.StotageSetting[i].SheetName == SheetName.GLPAK.ToString())
                            { _SheetAreaCollectIni.StotageSetting[j].RankName = RankName.NoUsed.ToString(); }
                        }
                        ((TextBox)StotageSettingTable.Keys.ToArray()[j]).Text = _SheetAreaCollectIni.StotageSetting[j].RankName;
                        continue;
                    }
                }
            }

            ucAllSheet1.SetAllSheetInformation(_SheetAreaCollectIni._AllSheetInformation);
            //    ReCalEachAreaInfor();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "semight files(*.Collect)|*.Collect|All files(*.*)|*.*";
            System.IO.Directory.CreateDirectory("C:\\LIV\\Config\\TestPlan\\SheetConfig\\"); // 收纳配置文件
            op.InitialDirectory = "C:\\LIV\\Config\\TestPlan\\SheetConfig\\"; // 收纳配置文件
            if (op.ShowDialog() == DialogResult.OK)
            {
                LoadCollectCfg(op.FileName);

            }
        }
        public void LoadCollectCfg(string CollectPath)
        {
            try
            {
                _SheetAreaCollectIni = null;
                if (IAutomationDevice.mGlobal.ToTryLoad<cAearSettingCollection>(ref _SheetAreaCollectIni, CollectPath))
                {
                    UpDateConfigToUI();
                }
                else
                {

                    MyMessageBox.Show("收纳配置文件载入失败！");
                    return;
                }
            }
            catch (Exception exp)
            {
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (ucAllSheet1.IsStorageConfigOK() == false)
                return;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            System.IO.Directory.CreateDirectory("C:\\LIV\\Config\\TestPlan\\SheetConfig\\"); // 收纳配置文件
            saveFileDialog.Filter = "semight files(*.Collect)|*.Collect|All files(*.*)|*.*";
            saveFileDialog.FilterIndex = 0;
            saveFileDialog.RestoreDirectory = true;
            saveFileDialog.CreatePrompt = true;
            saveFileDialog.FileName = null;
            saveFileDialog.Title = "Save";
            saveFileDialog.InitialDirectory = "C:\\LIV\\Config\\TestPlan\\SheetConfig\\"; // 收纳配置文件
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                UpDateUIToConfig();
                IAutomationDevice.mGlobal.TryToSave<cAearSettingCollection>(_SheetAreaCollectIni, saveFileDialog.FileName);
                unLoadCollectFilePath = saveFileDialog.FileName;
                MyMessageBox.Show("收纳文件保存成功！");

            }
        }


        public void Initial()
        {

            button1.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;
            button2.Visible = GlobalTool.SysIni.IsTestPlanEditEnable;

            Sheet1list.Clear();
            Sheet2list.Clear();
            Sheet3list.Clear();
            Sheet4list.Clear();
            GLPAKlist.Clear();
            GLPAKlist_NG.Clear();
            GLPAKlist_Load.Clear();
            cblist.Clear();
            cbGPLAKlist.Clear();
            StotageSettingTable.Clear();

            LstTxtBox.Add(txtProject1);
            LstTxtBox.Add(txtProject2);
            LstTxtBox.Add(txtProject3);
            LstTxtBox.Add(txtProject4);
            LstTxtBox.Add(txtProject5);
            LstTxtBox.Add(txtProject6);
            LstTxtBox.Add(txtProject7);
            LstTxtBox.Add(txtProject8);
            LstTxtBox.Add(txtProject9);
            LstTxtBox.Add(txtProject10);
            LstTxtBox.Add(txtProject11);
            LstTxtBox.Add(txtProject12);
            LstTxtBox.Add(txtProject13);
            LstTxtBox.Add(txtProject14);
            LstTxtBox.Add(txtProject15);
            LstTxtBox.Add(txtProject16);


            Sheet1list.Add(ucSheetSetting1);
            Sheet1list.Add(ucSheetSetting2);
            Sheet1list.Add(ucSheetSetting3);
            Sheet1list.Add(ucSheetSetting4);
            Sheet1list.Add(ucSheetSetting5);
            Sheet1list.Add(ucSheetSetting6);
            Sheet1list.Add(ucSheetSetting7);
            Sheet1list.Add(ucSheetSetting8);

            Sheet2list.Add(ucSheetSetting9);
            Sheet2list.Add(ucSheetSetting10);
            Sheet2list.Add(ucSheetSetting11);
            Sheet2list.Add(ucSheetSetting12);
            Sheet2list.Add(ucSheetSetting13);
            Sheet2list.Add(ucSheetSetting14);
            Sheet2list.Add(ucSheetSetting15);
            Sheet2list.Add(ucSheetSetting16);

            Sheet3list.Add(ucSheetSetting17);
            Sheet3list.Add(ucSheetSetting18);
            Sheet3list.Add(ucSheetSetting19);
            Sheet3list.Add(ucSheetSetting20);
            Sheet3list.Add(ucSheetSetting21);
            Sheet3list.Add(ucSheetSetting22);
            Sheet3list.Add(ucSheetSetting23);
            Sheet3list.Add(ucSheetSetting24);


            Sheet4list.Add(ucSheetSetting25);
            Sheet4list.Add(ucSheetSetting26);
            Sheet4list.Add(ucSheetSetting27);
            Sheet4list.Add(ucSheetSetting28);
            Sheet4list.Add(ucSheetSetting29);
            Sheet4list.Add(ucSheetSetting30);
            Sheet4list.Add(ucSheetSetting31);
            Sheet4list.Add(ucSheetSetting32);


            GLPAKlist.Add(ucSheetSetting33);
            GLPAKlist.Add(ucSheetSetting34);
            GLPAKlist.Add(ucSheetSetting35);
            GLPAKlist.Add(ucSheetSetting36);
            GLPAKlist.Add(ucSheetSetting37);
            GLPAKlist.Add(ucSheetSetting38);
            GLPAKlist.Add(ucSheetSetting39);
            GLPAKlist.Add(ucSheetSetting40);

            for (int i = 0; i < GLPAKlist.Count; i++)
            {
                Sheet1list[i].GetParameter().AearName = "区域" + (i + 1).ToString();
                Sheet2list[i].GetParameter().AearName = "区域" + (i + 1).ToString();
                Sheet3list[i].GetParameter().AearName = "区域" + (i + 1).ToString();
                Sheet4list[i].GetParameter().AearName = "区域" + (i + 1).ToString();
                GLPAKlist[i].GetParameter().AearName = "区域" + (i + 1).ToString();
            }

            GLPAKlist_NG.Add(ucNGSheetSetting1);
            GLPAKlist_NG.Add(ucNGSheetSetting2);

            for (int i = 0; i < GLPAKlist_NG.Count; i++)
            {
                GLPAKlist_NG[i].GetParameter().AearName = "区域" + (i + 1).ToString();
            }
            
            GLPAKlist_Load.Add(ucSheetSetting41);
            GLPAKlist_Load.Add(ucSheetSetting42);
            GLPAKlist_Load.Add(ucSheetSetting43);
            GLPAKlist_Load.Add(ucSheetSetting44);
            GLPAKlist_Load.Add(ucSheetSetting45);
            GLPAKlist_Load.Add(ucSheetSetting46);
            GLPAKlist_Load.ForEach(x => x.IsLoad = true);

            for (int i = 0; i < GLPAKlist_Load.Count; i++)
            {
                GLPAKlist_Load[i].GetParameter().AearName = "区域" + (i + 1).ToString();
            }

            cblist.Add(cbSheet1Aear1);
            cblist.Add(cbSheet1Aear2);
            cblist.Add(cbSheet1Aear3);
            cblist.Add(cbSheet1Aear4);
            cblist.Add(cbSheet1Aear5);
            cblist.Add(cbSheet1Aear6);
            cblist.Add(cbSheet1Aear7);
            cblist.Add(cbSheet1Aear8);
            cblist.Add(cbSheet2Aear1);
            cblist.Add(cbSheet2Aear2);
            cblist.Add(cbSheet2Aear3);
            cblist.Add(cbSheet2Aear4);
            cblist.Add(cbSheet2Aear5);
            cblist.Add(cbSheet2Aear6);
            cblist.Add(cbSheet2Aear7);
            cblist.Add(cbSheet2Aear8);
            cblist.Add(cbSheet3Aear1);
            cblist.Add(cbSheet3Aear2);
            cblist.Add(cbSheet3Aear3);
            cblist.Add(cbSheet3Aear4);
            cblist.Add(cbSheet3Aear5);
            cblist.Add(cbSheet3Aear6);
            cblist.Add(cbSheet3Aear7);
            cblist.Add(cbSheet3Aear8);
            cblist.Add(cbSheet4Aear1);
            cblist.Add(cbSheet4Aear2);
            cblist.Add(cbSheet4Aear3);
            cblist.Add(cbSheet4Aear4);
            cblist.Add(cbSheet4Aear5);
            cblist.Add(cbSheet4Aear6);
            cblist.Add(cbSheet4Aear7);
            cblist.Add(cbSheet4Aear8);

            cbGPLAKlist.Add(cbSheet5Aear1);
            cbGPLAKlist.Add(cbSheet5Aear2);
            cbGPLAKlist.Add(cbSheet5Aear3);
            cbGPLAKlist.Add(cbSheet5Aear4);
            cbGPLAKlist.Add(cbSheet5Aear5);
            cbGPLAKlist.Add(cbSheet5Aear6);
            cbGPLAKlist.Add(cbSheet5Aear7);
            cbGPLAKlist.Add(cbSheet5Aear8);


            for (int i = 0; i < groupBox1.Controls.Count; i++)
            {
                if (groupBox1.Controls[i] is TextBox)
                {
                    ((TextBox)groupBox1.Controls[i]).Text = "NG";
                    ((TextBox)groupBox1.Controls[i]).MouseHover += 收纳配置_MouseEnter;
                    ((TextBox)groupBox1.Controls[i]).MouseLeave += 收纳配置_MouseLeave;
                }
            }

            for (int i = 0; i < cblist.Count; i++)
            {
                if (i < 8)
                    StotageSettingTable.Add(cblist[i], "Sheet1_区域" + (i + 1).ToString());
                if (i >= 8 && i < 16)
                    StotageSettingTable.Add(cblist[i], "Sheet2_区域" + (i - 8 + 1).ToString());
                if (i >= 16 && i < 24)
                    StotageSettingTable.Add(cblist[i], "Sheet3_区域" + (i - 16 + 1).ToString());
                if (i >= 24 && i < 32)
                    StotageSettingTable.Add(cblist[i], "Sheet4_区域" + (i - 24 + 1).ToString());
            }

            for (int i = 0; i < cbGPLAKlist.Count; i++)
            {
                StotageSettingTable.Add(cbGPLAKlist[i], "GLPAK_区域" + (i + 1).ToString());
                cbGPLAKlist[i].Visible = GlobalTool.SysIni.IsInstallGelPak;
                label5.Visible = GlobalTool.SysIni.IsInstallGelPak;

            }
            if (GlobalTool.SysIni.IsInstallGelPak == false)
                tabControl1.TabPages.Remove(tabPage6);
            else
            {
                if (tabControl1.TabPages.Contains(tabPage6) == false)
                    tabControl1.TabPages.Add(tabPage6);
            }
            comboBox1.Items.Clear();
            StorgaeNameLst.Clear();
            List<string> RKtmp = GlobalTool.GetUserRankName("c:\\LIV\\Config\\TestData.mdb");
            for (int i = 0; i < RKtmp.Count; i++)
            {
                comboBox1.Items.Add(RKtmp[i]);
                StorgaeNameLst.Add(RKtmp[i]);
                LstTxtBox[i].Text = RKtmp[i];
            }
            comboBox1.Items.Add("NG");
            comboBox1.Items.Add("NoUsed");
            StorgaeNameLst.Add("NG");
            StorgaeNameLst.Add("NoUsed");
        }

        private void 收纳配置_MouseLeave(object sender, EventArgs e)
        {
            // CurrentTxtBox = (TextBox)sender;

            //  CurrentTxtBox.Visible = true;
        }

        private TextBox CurrentTxtBox = null;
        private void 收纳配置_MouseEnter(object sender, EventArgs e)
        {
            CurrentTxtBox = (TextBox)sender;
            comboBox1.Parent = this.groupBox1;
            comboBox1.BringToFront();
            comboBox1.Location = CurrentTxtBox.Location;
            comboBox1.Size = CurrentTxtBox.Size;
            comboBox1.Text = CurrentTxtBox.Text;
            comboBox1.Visible = true;
        }

        public List<string> StorgaeNameLst = new List<string>();


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                CurrentTxtBox.Text = comboBox1.Text;
                CurrentTxtBox.Visible = true;
                comboBox1.Location = CurrentTxtBox.Location;
                comboBox1.Size = CurrentTxtBox.Size;
                comboBox1.Visible = false;
            }
            catch
            { }

        }

        private void ucAllSheet1_Load(object sender, EventArgs e)
        {

        }
    }
}
