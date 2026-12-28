using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.SubForm
{
    public partial class FrmFixtureInfo : WeifenLuo.WinFormsUI.Docking.DockContent
    {
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);
        private static FrmFixtureInfo _instance;
        public  List<UcFinshBone> LoadFishBoneInfor = new List<UcFinshBone>();
        public  List<UcFinshBone> UnLoadFishBoneInfor = new List<UcFinshBone>();
        /// <summary>
        /// 上料WafflePack
        /// </summary>
        public  List<ucGelPake> LoadWafflePackInfor = new List<ucGelPake>();

        /// <summary>
        /// 下料WafflePack OK
        /// </summary>
        public  List<ucGelPake> UnLoadWafflePackInfor = new List<ucGelPake>();

        /// <summary>
        /// 下料WafflePack NG
        /// </summary>
        public  List<ucGelPake> UnLoadWafflePack_NG = new List<ucGelPake>();
        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        public static FrmFixtureInfo Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new FrmFixtureInfo();

                }
                return _instance;
            }
        }
        public FrmFixtureInfo()
        {
            InitializeComponent();
            for (int i = 0; i < 10; i++)
            {
                LstLable.Add(new Button() { Name = $"Label{i}" }); 
            }
        }
        List<Button> LstLable = new List<Button>();
        CustomToolTip custom = new CustomToolTip();
        bool OnlyRunOnce = false;//只运行一次，方式GDI持续增长
        public void InitalColorPanel()
        {
            if (OnlyRunOnce)
                return;
            OnlyRunOnce = true;

            //panel1.BorderStyle = BorderStyle.FixedSingle;
            //panel1.AutoScroll = true; // 启用自动滚动
            panel1.Controls.Clear();
            // 添加一些内容到 Panel
            for (int i = 0; i <Enum.GetNames(typeof( ColorType)).Length; i++)
            {
                
                
                custom = new CustomToolTip();
                LstLable[i].Parent = panel1;
                
                ColorType tmp = ((ColorType)Enum.Parse(typeof(ColorType), Enum.GetNames(typeof(ColorType))[i]));
                LstLable[i].TextAlign = ContentAlignment.MiddleCenter;
                LstLable[i].Text = tmp.ToString();
                LstLable[i].AutoSize = false;
                Color color = Color.FromArgb((int)tmp);
                LstLable[i].ForeColor = color;
                LstLable[i].BackColor = LstLable[i].ForeColor;
                custom.SetContent(GetEnumDescription((ColorType)Enum.Parse(typeof(ColorType), Enum.GetNames(typeof(ColorType))[i])));
                custom.SetToolTip(LstLable[i], GetEnumDescription((ColorType)Enum.Parse(typeof(ColorType), Enum.GetNames(typeof(ColorType))[i])));

                LstLable[i].Size = new Size(50, 20);
                LstLable[i].Location = new System.Drawing.Point(10+50*i, 10);
                LstLable[i].Visible = true;
            }
        }
         string GetEnumDescription(Enum value)
        {
            var fieldInfo = value.GetType().GetField(value.ToString());
            var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : value.ToString();
        }
        
        private void FrmFixtureInfo_Load(object sender, EventArgs e)
        {
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
            this.CloseButton = false;
           

        }
        public void InitialFixTureInfor(int FixtureCount = 5)
        {
            InitalColorPanel();

            if (GlobalTool.ProductIni == null) return;

            LoadFishBoneInfor.Clear();
            LoadFishBoneInfor.Add(ucFinshBone4);
            LoadFishBoneInfor.Add(ucFinshBone5);
            LoadFishBoneInfor.Add(ucFinshBone6);
            LoadFishBoneInfor.Add(ucFinshBone7);

            UnLoadFishBoneInfor.Clear();
            UnLoadFishBoneInfor.Add(ucFinshBone1);
            UnLoadFishBoneInfor.Add(ucFinshBone2);
            UnLoadFishBoneInfor.Add(ucFinshBone3);

            for (int i = 0; i < LoadFishBoneInfor.Count; i++)
            {
                LoadFishBoneInfor[i].FishBoneFunType = eFishBoneFunType.Load;
                LoadFishBoneInfor[i].SideCount = GlobalTool.LoadFishBoneParam.FixtureSlotCount;               
                LoadFishBoneInfor[i].InitialUI();
                LoadFishBoneInfor[i].SetFishBoneIndex( i);
            }
            for (int i = 0; i < UnLoadFishBoneInfor.Count; i++)
            {
                UnLoadFishBoneInfor[i].FishBoneFunType = eFishBoneFunType.UnLoad;
                UnLoadFishBoneInfor[i].SideCount = GlobalTool.UnLoadFishBoneParam.FixtureSlotCount;
                
                UnLoadFishBoneInfor[i].InitialUI();
                UnLoadFishBoneInfor[i].SetFishBoneIndex(i);
            }
            // 下料华夫盒NG
            UnLoadWafflePack_NG.Clear();
            int rows = 6; int cols = 6;
            GlobalTool.GetRowColFormWaffle("NG", ref rows, ref cols);
            ucGelPake1.InitialUI(rows, cols);
            ucGelPake2.InitialUI(rows, cols);
            ucGelPake3.InitialUI(rows, cols);
            ucGelPake4.InitialUI(rows, cols);

            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone)
            {
                UnLoadWafflePack_NG.Add(ucGelPake1);
                UnLoadWafflePack_NG.Add(ucGelPake2);
            }
            else // WafflePack
            {
                UnLoadWafflePack_NG.Add(ucGelPake3);
                UnLoadWafflePack_NG.Add(ucGelPake4);
            }
            
            for (int i = 0; i < UnLoadWafflePack_NG.Count; i++)
            {
                UnLoadWafflePack_NG[i].IsLoad = false;
                UnLoadWafflePack_NG[i].UpdateBoxInfo(true, i + 1);
            }

            // 上料华夫盒
            GlobalTool.GetRowColFormWaffle("Load", ref rows, ref cols);
            ucGelPake9.InitialUI(rows, cols);
            ucGelPake10.InitialUI(rows, cols);
            ucGelPake11.InitialUI(rows, cols);
            ucGelPake12.InitialUI(rows, cols);
            ucGelPake13.InitialUI(rows, cols);
            ucGelPake14.InitialUI(rows, cols);
 
            LoadWafflePackInfor.Clear();
            LoadWafflePackInfor.Add(ucGelPake9);
            LoadWafflePackInfor.Add(ucGelPake10);
            LoadWafflePackInfor.Add(ucGelPake11);
            LoadWafflePackInfor.Add(ucGelPake12);
            LoadWafflePackInfor.Add(ucGelPake13);
            LoadWafflePackInfor.Add(ucGelPake14);
            for (int i = 0; i < LoadWafflePackInfor.Count; i++)
            {
                LoadWafflePackInfor[i].IsLoad = true;
                LoadWafflePackInfor[i].UpdateBoxInfo(false, i + 1);
            }

            // 下料华夫盒OK
            GlobalTool.GetRowColFormWaffle("Unload", ref rows, ref cols);
            ucGelPake5.InitialUI(rows, cols);
            ucGelPake6.InitialUI(rows, cols);
            ucGelPake7.InitialUI(rows, cols);
            ucGelPake8.InitialUI(rows, cols);
            UnLoadWafflePackInfor.Clear();
            UnLoadWafflePackInfor.Add(ucGelPake5);
            UnLoadWafflePackInfor.Add(ucGelPake6);
            UnLoadWafflePackInfor.Add(ucGelPake7);
            UnLoadWafflePackInfor.Add(ucGelPake8);
            for (int i = 0; i < UnLoadWafflePackInfor.Count; i++)
            {
                UnLoadWafflePackInfor[i].IsLoad = false;
                UnLoadWafflePackInfor[i].UpdateBoxInfo(false, i + 1);
            }

        }

        public bool InitialFishBone(eFishBoneFunType FishBoneFunType,int Index, SingleFishBoneParameter parameter)
        {
            switch (FishBoneFunType)
            {
                case eFishBoneFunType.Load:
                    if (LoadFishBoneInfor.Count <= Index)
                        return false;
                    //LoadFishBoneInfor[Index] = parameter;


                    break;
                case eFishBoneFunType.UnLoad:
                    if (UnLoadFishBoneInfor.Count <= Index)
                        return false;

                    break;
            }
            return true;
        }


        /// <summary>
        /// 下料区更新
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {

            if (GlobalTool.ProductIni == null)
            {
                MessageBox.Show("Pls Select One MotionRecipe!");
                return;

            }
            #region 更新下料坐标
            //Waffle Pack
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack) 
            {
                // 下料Waffle_Pack
                if (GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Unload.Count > 0)
                {
                    for (int i = 0; i < UnLoadWafflePackInfor.Count; i++)
                    {
                        UnLoadWafflePackInfor[i].SetUnloadHafflePackPos(GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Unload[i]);
                    }
                }
                try
                {
                    //手动操作.Instance.nud_UnLoadTypeNo.Minimum = 1;
                    //手动操作.Instance.nud_UnLoadTypeNo.Maximum = UnLoadWafflePackInfor.Count;

                    //手动操作.Instance.nud_UnLoadRow.Minimum = 1;
                    //手动操作.Instance.nud_UnLoadRow.Maximum = UnLoadWafflePackInfor[0]._rowNum;

                    //手动操作.Instance.nud_UnLoadCol.Minimum = 1;
                    //手动操作.Instance.nud_UnLoadCol.Maximum = UnLoadWafflePackInfor[0]._colNum;
                }
                catch
                { }
            }
            // NG下料都是Waffle_Pack
            if (GlobalTool.ProductIni.SheetAreaCollectIni?.SheetAearSettingCollection_NG.Count > 0) // zxf 20241207
            {
                for (int i = 0; i < UnLoadWafflePack_NG.Count; i++)
                {
                    UnLoadWafflePack_NG[i].SetUnloadHafflePackPos(GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_NG[i]);
                }
            }
            // 鱼骨夹具
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone) // zxf 20241206
            {
                for (int i = 0; i <UnLoadFishBoneInfor.Count; i++)
                {
                    UnLoadFishBoneInfor[i].SetFishBoneDiePos(GlobalTool.ProductIni.ToolR_PickPosZ, GlobalTool.ProductIni.UnLoadPutDieZPos);
                }
            }
            #endregion

            #region 更新上料坐标

            // 鱼骨夹具
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone) 
            {
                //更新上料拍照位置
                for (int i = 0; i < LoadFishBoneInfor.Count; i++)
                {
                    LoadFishBoneInfor[i].SetFishBoneDiePos(GlobalTool.ProductIni.ToolR_PickPosZ, GlobalTool.ProductIni.UnLoadPutDieZPos);
                }

                //try
                //{
                //    //手动操作.Instance.nud_FixtureNo.Minimum = 1;
                //    //手动操作.Instance.nud_FixtureNo.Maximum = LoadFishBoneInfor.Count;

                //    //手动操作.Instance.nud_FixtureRow.Minimum = 1;
                //    //手动操作.Instance.nud_FixtureRow.Maximum = LoadFishBoneInfor.;

                //    //手动操作.Instance.nud_FixtureCol.Minimum = 1;
                //    //手动操作.Instance.nud_FixtureCol.Maximum = UnLoadWafflePackInfor[0]._colNum;
                //}
                //catch
                //{ }
            }
                
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack) 
            {
                // 上料Waffle_Pack
                if (GlobalTool.ProductIni.SheetAreaCollectIni?.SheetAearSettingCollection_Load.Count > 0)
                {
                    for (int i = 0; i < LoadWafflePackInfor.Count; i++)
                    {
                        LoadWafflePackInfor[i].SetLoadHafflePackPos(GlobalTool.ProductIni.SheetAreaCollectIni.SheetAearSettingCollection_Load[i]);
                    }
                }
                try
                {
                    手动操作.Instance.nud_FixtureNo.Minimum = 1;
                    手动操作.Instance.nud_FixtureNo.Maximum = LoadWafflePackInfor.Count;

                    手动操作.Instance.nud_FixtureRow.Minimum = 1;
                    手动操作.Instance.nud_FixtureRow.Maximum = LoadWafflePackInfor[0]._rowNum;

                    手动操作.Instance.nud_FixtureCol.Minimum = 1;
                    手动操作.Instance.nud_FixtureCol.Maximum = LoadWafflePackInfor[0]._colNum;
                }
                catch
                { }
            }

            #endregion


            if (GlobalTool.ProductIni.fixtureUnLoadType == FixtureUnLoadType.CorrespondLoad)
            {                
                for (int i = 0; i < UnLoadFishBoneInfor.Count; i++)
                {
                    UnLoadFishBoneInfor[i].FishBoneInfor.UpdateFixChooseStatus(LoadFishBoneInfor[i].GetFishBoneEnable());
                    for (int row = 0; row < 2; row++)
                    {
                        for (int col1 = 1; col1 <= GlobalTool.UnLoadFishBoneParam.FixtureSlotCount; col1++)
                        {
                            int col = row * GlobalTool.UnLoadFishBoneParam.FixtureSlotCount + col1;
                            bool lret = LoadFishBoneInfor[i]. FishBoneInfor.GetDieTestStatusByRowCol(row, col);
                            UnLoadFishBoneInfor[i].FishBoneInfor.UpDateDieStatusByRowCol(row, col, lret, Color.LightBlue);
                        }
                    }
                }
            }
        }
        public void FixtureEnable(bool enable)
        {
            UnLoadFishBoneInfor.ForEach(x => x.Enabled = enable);
            LoadFishBoneInfor.ForEach(x => x.Enabled = enable);
            LoadWafflePackInfor.ForEach(x => x.Enabled = enable);
            UnLoadWafflePackInfor.ForEach(x => x.Enabled = enable);
            UnLoadWafflePack_NG.ForEach(x => x.Enabled = enable);
        }

        public void SetUI()
        {
            tabControlEx5.TabPages.Clear();

            // 鱼骨夹具
            if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Fishbone) // zxf 20241206
            {
                tabControlEx5.TabPages.Add(tabPage_UnloadFishBone);
            }
            else if (GlobalTool.ProductIni.unLoadLoactionType == UnLoadLoactionType.Waffle_Pack) // zxf 20241206
            {
                tabControlEx5.TabPages.Add(tabPage_UnloadHafflePack);
            }

            // 鱼骨夹具
            if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Fishbone) // zxf 20241207
            {
                tabControlEx5.TabPages.Add(tabPage_LoadFishBone);
            }
            else if (GlobalTool.ProductIni.loadLoactionType == LoadLoactionType.Waffle_Pack) // zxf 20241207
            {
                tabControlEx5.TabPages.Add(tabPage_LoadHafflePack);
            }
        }       
    }

}
