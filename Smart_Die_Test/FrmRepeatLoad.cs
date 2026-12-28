using Smart_Die_Test.SubForm;
using STD_IFrameWork;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace Smart_Die_Test
{
    public partial class FrmRepeatLoad : Form
    {  /// <summary>
       /// 上料鱼骨夹具
       /// </summary>
        public List<UcFinshBone> TmpLoadFixtrueInfor = new List<UcFinshBone>();

        /// <summary>
        /// 上料WafflePac
        /// </summary>
        public List<ucGelPake> TmpLoadWafflePackInfor = new List<ucGelPake>();

        /// <summary>
        /// 下料鱼骨夹具
        /// </summary>
        public List<UcFinshBone> TmpUnLoadFixtrueInfor = new List<UcFinshBone>();

        /// <summary>
        /// 下料WafflePack OK
        /// </summary>
        public List<ucGelPake> TmpUnLoadWafflePackInfor = new List<ucGelPake>();

        /// <summary>
        /// 下料WafflePack NG
        /// </summary>
        public List<ucGelPake> TmpUnLoadWafflePack_NG = new List<ucGelPake>();
        public FrmRepeatLoad()
        {
            InitializeComponent();
        }
        private static FrmRepeatLoad _instance;
        public bool IsUpdateLoad = true;
        public static FrmRepeatLoad Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new FrmRepeatLoad();

                }
                return _instance;
            }
        }
        private void FrmRepeatLoad_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;
            try
            {
                SetUI();
                GlobalTool.LogView.LogInfor($"FrmRepeatLoad_Load：SetUI",
$"FrmRepeatLoad_Load：SetUI", Color.Black);
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"FrmRepeatLoad_Load：SetUI异常{ex.ToString()}",
$"FrmRepeatLoad_Load：SetUI异常{ex.ToString()}", Color.Red);
            }
            try
            {
                InitialFixTureInfor();
                GlobalTool.LogView.LogInfor($"FrmRepeatLoad_Load：InitialFixTureInfor",
$"FrmRepeatLoad_Load：InitialFixTureInfor", Color.Black);
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"FrmRepeatLoad_Load：InitialFixTureInfor异常{ex.ToString()}",
$"FrmRepeatLoad_Load：InitialFixTureInfor异常{ex.ToString()}", Color.Red);
            }

            ForceRefreshTab();

        }
        public void SetUI()
        {
            tabControlEx5.TabPages.Clear();
            // 鱼骨夹具
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone && IsUpdateLoad == false)
            {
                tabControlEx5.TabPages.Add(tabPage_UnloadFishBone);
            }
            else if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack && IsUpdateLoad == false)
            {
                tabControlEx5.TabPages.Add(tabPage_UnloadHafflePack);
            }

            // 鱼骨夹具
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone && IsUpdateLoad) // zxf 20241207
            {
                tabControlEx5.TabPages.Add(tabPage_LoadFishBone);
            }
            else if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack && IsUpdateLoad) // zxf 20241207
            {
                tabControlEx5.TabPages.Add(tabPage_LoadHafflePack);
            }
        }

        private void ForceRefreshTab()
        {
            if (tabControlEx5.SelectedTab != null)
            {
                tabControlEx5.SelectedTab.SuspendLayout();

                tabControlEx5.SelectedTab.Invalidate(true);
                tabControlEx5.SelectedTab.Update();
                tabControlEx5.SelectedTab.ResumeLayout(true);
            }
        }
        public void InitialFixTureInfor(int FixtureCount = 5)
        {
            if (GlobalTool.ProductIni == null) return;
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone && IsUpdateLoad == false)
            {
                TmpUnLoadFixtrueInfor.Clear();
                TmpUnLoadFixtrueInfor.Add(ucFinshBone1);
                TmpUnLoadFixtrueInfor.Add(ucFinshBone2);
                TmpUnLoadFixtrueInfor.Add(ucFinshBone3);

                for (int i = 0; i < TmpUnLoadFixtrueInfor.Count; i++)
                {
                    TmpUnLoadFixtrueInfor[i].FishBoneFunType = eFishBoneFunType.UnLoad;
                    TmpUnLoadFixtrueInfor[i].SideCount = GlobalTool.UnLoadFishBoneParam.FixtureSlotCount;
                    TmpUnLoadFixtrueInfor[i].SetFishBoneIndex(i);
                    TmpUnLoadFixtrueInfor[i].InitialUI();
                }

                TmpUnLoadWafflePack_NG.Clear();
                int rows = 6; int cols = 6;
                GlobalTool.GetRowColFormWaffle("NG", ref rows, ref cols);
                ucGelPake1.InitialUI(rows, cols);
                ucGelPake2.InitialUI(rows, cols);
                TmpUnLoadWafflePack_NG.Add(ucGelPake1);
                TmpUnLoadWafflePack_NG.Add(ucGelPake2);
                for (int i = 0; i < TmpUnLoadWafflePack_NG.Count; i++)
                {
                    TmpUnLoadWafflePack_NG[i].IsLoad = false;
                    TmpUnLoadWafflePack_NG[i].UpdateBoxInfo(true, i + 1);
                }
            }
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack && IsUpdateLoad == false) // zxf 20241206
            {
                TmpUnLoadWafflePack_NG.Clear();
                int rows = 6; int cols = 6;
                GlobalTool.GetRowColFormWaffle("NG", ref rows, ref cols);
                ucGelPake3.InitialUI(rows, cols);
                ucGelPake4.InitialUI(rows, cols);
                TmpUnLoadWafflePack_NG.Add(ucGelPake3);
                TmpUnLoadWafflePack_NG.Add(ucGelPake4);
                for (int i = 0; i < TmpUnLoadWafflePack_NG.Count; i++)
                {
                    TmpUnLoadWafflePack_NG[i].IsLoad = false;
                    TmpUnLoadWafflePack_NG[i].UpdateBoxInfo(true, i + 1);
                }

                // 下料华夫盒OK
                TmpUnLoadWafflePackInfor.Clear();
                GlobalTool.GetRowColFormWaffle("Unload", ref rows, ref cols);
                ucGelPake5.InitialUI(rows, cols);
                ucGelPake6.InitialUI(rows, cols);
                ucGelPake7.InitialUI(rows, cols);
                ucGelPake8.InitialUI(rows, cols);

                TmpUnLoadWafflePackInfor.Add(ucGelPake5);
                TmpUnLoadWafflePackInfor.Add(ucGelPake6);
                TmpUnLoadWafflePackInfor.Add(ucGelPake7);
                TmpUnLoadWafflePackInfor.Add(ucGelPake8);

                for (int i = 0; i < TmpUnLoadWafflePackInfor.Count; i++)
                {
                    TmpUnLoadWafflePackInfor[i].IsLoad = false;
                    TmpUnLoadWafflePackInfor[i].UpdateBoxInfo(false, i + 1);
                }
            }
            // 鱼骨夹具
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone && IsUpdateLoad)
            {
                TmpLoadFixtrueInfor.Clear();
                TmpLoadFixtrueInfor.Add(ucFinshBone4);
                TmpLoadFixtrueInfor.Add(ucFinshBone5);
                TmpLoadFixtrueInfor.Add(ucFinshBone6);
                TmpLoadFixtrueInfor.Add(ucFinshBone7);
                for (int i = 0; i < TmpLoadFixtrueInfor.Count; i++)
                {
                    TmpLoadFixtrueInfor[i].FishBoneFunType = eFishBoneFunType.Load;
                    TmpLoadFixtrueInfor[i].SideCount = GlobalTool.LoadFishBoneParam.FixtureSlotCount;
                    TmpLoadFixtrueInfor[i].SetFishBoneIndex(i);
                    TmpLoadFixtrueInfor[i].InitialUI();
                }
            }
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack && IsUpdateLoad)
            {
                // 上料华夫盒
                TmpLoadWafflePackInfor.Clear();
                TmpLoadWafflePackInfor.Add(ucGelPake9);
                TmpLoadWafflePackInfor.Add(ucGelPake10);
                TmpLoadWafflePackInfor.Add(ucGelPake11);
                TmpLoadWafflePackInfor.Add(ucGelPake12);
                TmpLoadWafflePackInfor.Add(ucGelPake13);
                TmpLoadWafflePackInfor.Add(ucGelPake14);
                for (int i = 0; i < TmpLoadWafflePackInfor.Count; i++)
                {
                    int rows = 6; int cols = 6;
                    GlobalTool.GetRowColFormWaffle("Load", ref rows, ref cols);
                    TmpLoadWafflePackInfor[i].InitialUI(rows, cols);
                    TmpLoadWafflePackInfor[i].IsLoad = true;
                    TmpLoadWafflePackInfor[i].UpdateBoxInfo(false, i + 1);
                }
            }

            foreach (var item in tabControlEx5.TabPages)
            {
                var page = item as TabPage;
                //page.Invalidate();
                //page.Update();
                page.Refresh();
            }


        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (GlobalTool.ProductIni == null) return;

            #region 更新下料坐标
            try
            {
                // 鱼骨夹具
                if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone && IsUpdateLoad == false) // zxf 20241206
                {
                    for (int i = 0; i < TmpUnLoadFixtrueInfor.Count; i++)
                    {
                        TmpUnLoadFixtrueInfor[i].SetFishBoneDiePos(GlobalTool.ProductIni.ToolR_PickPosZ, GlobalTool.ProductIni.UnLoadPutDieZPos);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"更新下料鱼骨信息异常：{ex.ToString()}", $"Update the unload fishbone information abnormality：{ex.ToString()}", Color.Red);
            }


            try
            {
                if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack && IsUpdateLoad == false)
                {
                    // 下料Waffle_Pack
                    if (GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Unload.Count > 0)
                    {
                        for (int i = 0; i < TmpUnLoadWafflePackInfor.Count; i++)
                        {
                            TmpUnLoadWafflePackInfor[i].SetUnloadHafflePackPos(GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Unload[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"更新下料华夫盒信息异常：{ex.ToString()}", $"Update the unload waffle information abnormality：{ex.ToString()}", Color.Red);
            }

            try
            {
                // NG下料都是Waffle_Pack
                if (GlobalTool.ProductIni.SheetAreaCollectIni?.SheetAearSettingCollection_NG.Count > 0)
                {
                    for (int i = 0; i < TmpUnLoadWafflePack_NG.Count; i++)
                    {
                        TmpUnLoadWafflePack_NG[i].SetUnloadHafflePackPos(GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_NG[i]);
                    }
                }

            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"更新NG华夫盒信息异常：{ex.ToString()}", $"Update the unload ng waffle information abnormality：{ex.ToString()}", Color.Red);
            }


            #endregion

            #region 更新上料坐标
            try
            {
                // 鱼骨夹具
                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone && IsUpdateLoad) // zxf 20241207
                {
                    //更新上料拍照位置
                    for (int i = 0; i < TmpLoadFixtrueInfor.Count; i++)
                    {
                        TmpLoadFixtrueInfor[i].SetFishBoneDiePos(GlobalTool.ProductIni.ToolR_PickPosZ, GlobalTool.ProductIni.UnLoadPutDieZPos);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"更新上料鱼骨信息异常：{ex.ToString()}", $"Update the load fishbone information abnormality：{ex.ToString()}", Color.Red);
            }

            try
            {
                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack && IsUpdateLoad) // zxf 20241207
                {
                    // 上料Waffle_Pack
                    if (GlobalTool.ProductIni.SheetAreaCollectIni?.SheetAearSettingCollection_Load.Count > 0)
                    {
                        for (int i = 0; i < TmpLoadWafflePackInfor.Count; i++)
                        {
                            TmpLoadWafflePackInfor[i].SetLoadHafflePackPos(GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Load[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"更新上料华夫盒信息异常：{ex.ToString()}", $"Update the Load waffle information abnormality：{ex.ToString()}", Color.Red);
            }



            #endregion

            GlobalTool.LogView.LogInfor("信息更新完成", "Information update completed", Color.Black);
            button1.Enabled = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                //先关门再更新
                if (!GlobalTool.SetDoorStatus(true))
                    return;


                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack && IsUpdateLoad)
                {
                    for (int i = 0; i < TmpLoadWafflePackInfor.Count; i++)
                    {
                        var Tmp = TmpLoadWafflePackInfor[i];
                        FrmFixtureInfo.Instance.LoadWafflePackInfor[i].FixtureEnableUse = Tmp.FixtureEnableUse;
                        FrmFixtureInfo.Instance.LoadWafflePackInfor[i].fixtureDieInfors = Tmp.fixtureDieInfors;
                        FrmFixtureInfo.Instance.LoadWafflePackInfor[i].UpdateFixChooseStatus(Tmp.FixtureEnableUse);
                    }
                    for (int i = 0; i < FrmFixtureInfo.Instance.LoadWafflePackInfor.Count; i++)
                    {
                        var Tmp = FrmFixtureInfo.Instance.LoadWafflePackInfor[i];
                        for (int n = 0; n < FrmFixtureInfo.Instance.LoadWafflePackInfor[i].fixtureDieInfors.Count; n++)
                        {
                            var Tmp1 = FrmFixtureInfo.Instance.LoadWafflePackInfor[i].fixtureDieInfors[n];
                            Tmp.UpDateDieStatusByRowCol(Tmp1.RowIndex, Tmp1.ColIndex, Tmp1.NeedTest, Tmp1.NeedTest ? Color.Blue : Color.Gray);
                        }
                    }
                }
                if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone && IsUpdateLoad)
                {
                    for (int i = 0; i < TmpLoadFixtrueInfor.Count; i++)
                    {
                        var Tmp = TmpLoadFixtrueInfor[i];
                        FrmFixtureInfo.Instance.LoadFishBoneInfor[i].SetFishBoneEnable(Tmp.GetFishBoneEnable());
                        FrmFixtureInfo.Instance.LoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors = Tmp.FishBoneInfor.fixtureDieInfors;
                    }
                    for (int i = 0; i < FrmFixtureInfo.Instance.LoadFishBoneInfor.Count; i++)
                    {

                        var Tmp = FrmFixtureInfo.Instance.LoadFishBoneInfor[i];
                        Tmp.ResetUI();
                        for (int n = 0; n < FrmFixtureInfo.Instance.LoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors.Count; n++)
                        {
                            var Tmp1 = FrmFixtureInfo.Instance.LoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors[n];
                            Tmp.FishBoneInfor.UpDateDieStatusByRowCol(Tmp1.RowIndex, Tmp1.ColIndex, Tmp1.NeedTest, Tmp1.NeedTest ? Color.Blue : Color.Gray);
                        }
                    }
                }
                if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone && IsUpdateLoad == false)
                {
                    for (int i = 0; i < TmpUnLoadFixtrueInfor.Count; i++)
                    {
                        var Tmp = TmpUnLoadFixtrueInfor[i];
                        FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].SetFishBoneEnable(Tmp.GetFishBoneEnable());
                        FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors = Tmp.FishBoneInfor.fixtureDieInfors;
                    }
                    for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadFishBoneInfor.Count; i++)
                    {

                        var Tmp = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i];
                        Tmp.ResetUI();
                        for (int n = 0; n < FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors.Count; n++)
                        {
                            var Tmp1 = FrmFixtureInfo.Instance.UnLoadFishBoneInfor[i].FishBoneInfor.fixtureDieInfors[n];
                            Tmp.FishBoneInfor.UpDateDieStatusByRowCol(Tmp1.RowIndex, Tmp1.ColIndex, Tmp1.NeedTest, Tmp1.NeedTest ? Color.Blue : Color.Gray);
                        }
                    }

                    for (int i = 0; i < TmpUnLoadWafflePack_NG.Count; i++)
                    {
                        var Tmp = TmpUnLoadWafflePack_NG[i];
                        FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].FixtureEnableUse = Tmp.FixtureEnableUse;
                        FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].fixtureDieInfors = Tmp.fixtureDieInfors;
                        FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].UpdateFixChooseStatus(Tmp.FixtureEnableUse);
                    }
                    for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadWafflePack_NG.Count; i++)
                    {
                        var Tmp = FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i];
                        for (int n = 0; n < FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].fixtureDieInfors.Count; n++)
                        {
                            var Tmp1 = FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].fixtureDieInfors[n];
                            Tmp.UpDateDieStatusByRowCol(Tmp1.RowIndex, Tmp1.ColIndex, Tmp1.NeedTest, Tmp1.NeedTest ? Color.Blue : Color.Gray);
                        }
                    }
                }


                if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack && IsUpdateLoad == false)
                {
                    for (int i = 0; i < TmpUnLoadWafflePackInfor.Count; i++)
                    {
                        var Tmp = TmpUnLoadWafflePackInfor[i];
                        FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i].FixtureEnableUse = Tmp.FixtureEnableUse;
                        FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i].fixtureDieInfors = Tmp.fixtureDieInfors;
                        FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i].UpdateFixChooseStatus(Tmp.FixtureEnableUse);
                    }
                    for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadWafflePackInfor.Count; i++)
                    {
                        var Tmp = FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i];
                        for (int n = 0; n < FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i].fixtureDieInfors.Count; n++)
                        {
                            var Tmp1 = FrmFixtureInfo.Instance.UnLoadWafflePackInfor[i].fixtureDieInfors[n];
                            Tmp.UpDateDieStatusByRowCol(Tmp1.RowIndex, Tmp1.ColIndex, Tmp1.NeedTest, Tmp1.NeedTest ? Color.Blue : Color.Gray);
                        }
                    }

                    for (int i = 0; i < TmpUnLoadWafflePack_NG.Count; i++)
                    {
                        var Tmp = TmpUnLoadWafflePack_NG[i];
                        FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].FixtureEnableUse = Tmp.FixtureEnableUse;
                        FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].fixtureDieInfors = Tmp.fixtureDieInfors;
                        FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].UpdateFixChooseStatus(Tmp.FixtureEnableUse);
                    }
                    for (int i = 0; i < FrmFixtureInfo.Instance.UnLoadWafflePack_NG.Count; i++)
                    {
                        var Tmp = FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i];
                        for (int n = 0; n < FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].fixtureDieInfors.Count; n++)
                        {
                            var Tmp1 = FrmFixtureInfo.Instance.UnLoadWafflePack_NG[i].fixtureDieInfors[n];
                            Tmp.UpDateDieStatusByRowCol(Tmp1.RowIndex, Tmp1.ColIndex, Tmp1.NeedTest, Tmp1.NeedTest ? Color.Blue : Color.Gray);
                        }
                    }
                }
                this.Close();
            }
            catch (Exception ex)
            {
                GlobalTool.LogView.LogInfor($"Update status error:{ex.ToString()}", $"Update status error:{ex.ToString()}", Color.Red);
            }
            GlobalTool.LogView.LogInfor("状态重置完成", "Status reset completed", Color.Black);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            GlobalTool.LogView.LogInfor($"{(sender as Button).Text} Click.", $"{(sender as Button).Text} Click.", Color.Black);


            if (!GlobalTool.EquipSetting.IsCheckDoorAlarm)
            {
                MessageBox.Show("Please enable the door monitoring function first.");
                return;
            }
            GlobalTool.SetDoorStatus(false);

            GlobalTool.LogView.LogInfor("Unlock the door!", "Unlock the door!", System.Drawing.Color.Black);
        }
    }
}
