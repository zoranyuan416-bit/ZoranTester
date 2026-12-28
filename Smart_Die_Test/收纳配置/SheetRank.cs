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
    // public delegate void SheetRankOver(string Msg);
    public partial class SheetRank : UserControl
    {
        //  public event SheetRankOver OnSheetRankOver;
        public SheetRank()
        {
            InitializeComponent();
            CColNudlist.Clear();
            CRowNudlist.Clear();
            cblist.Clear();
            pbxlist.Clear();



            CColNudlist.Add(nud_ContinuousCol_1);
            CColNudlist.Add(nud_ContinuousCol_2);
            CColNudlist.Add(nud_ContinuousCol_3);
            CColNudlist.Add(nud_ContinuousCol_4);
            CColNudlist.Add(nud_ContinuousCol_5);
            CColNudlist.Add(nud_ContinuousCol_6);
            CColNudlist.Add(nud_ContinuousCol_7);
            CColNudlist.Add(nud_ContinuousCol_8);


            CRowNudlist.Add(nud_ContinuousRow_1);
            CRowNudlist.Add(nud_ContinuousRow_2);
            CRowNudlist.Add(nud_ContinuousRow_3);
            CRowNudlist.Add(nud_ContinuousRow_4);
            CRowNudlist.Add(nud_ContinuousRow_5);
            CRowNudlist.Add(nud_ContinuousRow_6);
            CRowNudlist.Add(nud_ContinuousRow_7);
            CRowNudlist.Add(nud_ContinuousRow_8);

            cblist.Add(comboBox1);
            cblist.Add(comboBox2);
            cblist.Add(comboBox3);
            cblist.Add(comboBox4);
            cblist.Add(comboBox5);
            cblist.Add(comboBox6);
            cblist.Add(comboBox7);
            cblist.Add(comboBox8);

            pbxlist.Add(label2);
            pbxlist.Add(label3);
            pbxlist.Add(label4);
            pbxlist.Add(label5);
            pbxlist.Add(label6);
            pbxlist.Add(label7);
            pbxlist.Add(label8);
            pbxlist.Add(label9);



            PreEndNudlist.Add(numericUpDown8);
            PreEndNudlist.Add(numericUpDown7);
            PreEndNudlist.Add(numericUpDown6);
            PreEndNudlist.Add(numericUpDown5);
            PreEndNudlist.Add(numericUpDown4);
            PreEndNudlist.Add(numericUpDown3);
            PreEndNudlist.Add(numericUpDown2);
            PreEndNudlist.Add(numericUpDown1);



            ContinuousNudlist.Add(numericUpDown16);
            ContinuousNudlist.Add(numericUpDown15);
            ContinuousNudlist.Add(numericUpDown14);
            ContinuousNudlist.Add(numericUpDown13);
            ContinuousNudlist.Add(numericUpDown12);
            ContinuousNudlist.Add(numericUpDown11);
            ContinuousNudlist.Add(numericUpDown10);
            ContinuousNudlist.Add(numericUpDown9);



            TempContinuousNudlist.Add(numericUpDown24);
            TempContinuousNudlist.Add(numericUpDown23);
            TempContinuousNudlist.Add(numericUpDown22);
            TempContinuousNudlist.Add(numericUpDown21);
            TempContinuousNudlist.Add(numericUpDown20);
            TempContinuousNudlist.Add(numericUpDown19);
            TempContinuousNudlist.Add(numericUpDown18);
            TempContinuousNudlist.Add(numericUpDown17);



            for (int i = 0; i < PreEndNudlist.Count; i++)
            {
                label12.Visible = !GlobalTool.SysIni.UnLoadMode1;
                label25.Visible = !GlobalTool.SysIni.UnLoadMode1;
                label15.Visible = GlobalTool.SysIni.UnLoadMode1;
                label16.Visible = GlobalTool.SysIni.UnLoadMode1;
                PreEndNudlist[i].Tag = i;
                ContinuousNudlist[i].Tag = i;

                TempContinuousNudlist[i].Tag = i;
                TempContinuousNudlist[i].Visible = GlobalTool.SysIni.UnLoadMode1;

                PreEndNudlist[i].Visible = GlobalTool.SysIni.UnLoadMode1;
                ContinuousNudlist[i].Visible = false;// GlobalTool.SysIni.UnLoadMode1;
                CColNudlist[i].Visible = !GlobalTool.SysIni.UnLoadMode1;
                CRowNudlist[i].Visible = !GlobalTool.SysIni.UnLoadMode1;

                PreContinuousNudlist.Add((int)ContinuousNudlist[i].Value);
            }
        }
        public void UpdateUI()
        {
            try
            {
                for (int i = 0; i < PreEndNudlist.Count; i++)
                {
                    label12.Visible = !GlobalTool.SysIni.UnLoadMode1;
                    label25.Visible = !GlobalTool.SysIni.UnLoadMode1;
                    label15.Visible = GlobalTool.SysIni.UnLoadMode1;
                    label16.Visible = GlobalTool.SysIni.UnLoadMode1;

                    TempContinuousNudlist[i].Tag = i;
                    TempContinuousNudlist[i].Visible = GlobalTool.SysIni.UnLoadMode1;

                    PreEndNudlist[i].Tag = i;
                    PreEndNudlist[i].Visible = GlobalTool.SysIni.UnLoadMode1;
                    ContinuousNudlist[i].Visible = false;// GlobalTool.SysIni.UnLoadMode1;
                    CColNudlist[i].Visible = !GlobalTool.SysIni.UnLoadMode1;
                    CRowNudlist[i].Visible = !GlobalTool.SysIni.UnLoadMode1;
                }
            }
            catch
            { }
        }

        List<NumericUpDown> TempContinuousNudlist = new List<NumericUpDown>();



        List<NumericUpDown> PreEndNudlist = new List<NumericUpDown>();
        List<NumericUpDown> ContinuousNudlist = new List<NumericUpDown>();
        List<int> PreContinuousNudlist = new List<int>();
        //List<NumericUpDown> StartColNudlist = new List<NumericUpDown>();
        //List<NumericUpDown> StartRowNudlist = new List<NumericUpDown>();
        List<NumericUpDown> CColNudlist = new List<NumericUpDown>();
        List<NumericUpDown> CRowNudlist = new List<NumericUpDown>();
        public List<cSingleAearSetting> AearRankSet = new List<cSingleAearSetting>();
        List<Label> cblist = new List<Label>();
        List<Label> pbxlist = new List<Label>();
        public string ControlName { set { try { label1.Text = value; } catch { } } get { return label1.Text; } }
        public List<cSingleAreaRankSetting> GetParmeter()
        {
            List<cSingleAreaRankSetting> tmp = new List<cSingleAreaRankSetting>();
            string sheetname1 = "";
            if (label1.Text == "收纳1")
                sheetname1 = SheetName.Sheet1.ToString();
            else
            {
                if (label1.Text == "收纳2")
                {
                    sheetname1 = SheetName.Sheet2.ToString();
                }
                else
                {
                    if (label1.Text == "收纳3")
                        sheetname1 = SheetName.Sheet3.ToString();
                    else
                    {
                        if (label1.Text == "收纳4")
                            sheetname1 = SheetName.Sheet4.ToString();
                        else
                        {
                            if (label1.Text == "GLPAK")
                                sheetname1 = SheetName.GLPAK.ToString();
                        }
                    }
                }
            }
            for (int i = 0; i < CColNudlist.Count; i++)
            {
                tmp.Add(new cSingleAreaRankSetting()
                {
                    ContinuousColCount = (int)CColNudlist[i].Value,
                    ContinuousRowCount = (int)CRowNudlist[i].Value,
                    AreaName = "区域" + (i + 1).ToString(),
                    SheetName = sheetname1,
                    RankName = cblist[i].Text,
                    Final = Convert.ToInt16(pbxlist[i].Text),
                    TotalCount = 0,
                    PreContinuousCount = (int)PreEndNudlist[i].Value,
                    NextContinuousCount = (int)ContinuousNudlist[i].Value


                }); ;
            }
            return tmp;
        }
        public void StartRefreshParameter()
        {
            //try
            //{
            //    for (int i = 0; i < ContinuousNudlist.Count; i++)
            //    {
            //        CColNudlist[i].Value = (decimal)((ContinuousNudlist[i].Value % AearRankSet[i].ColMaxCount) == 0 ? 1 : (ContinuousNudlist[i].Value % AearRankSet[i].ColMaxCount));
            //        CRowNudlist[i].Value = (decimal)(Math.Floor((ContinuousNudlist[i].Value / AearRankSet[i].ColMaxCount)) == 0 ? 1 : Math.Floor((ContinuousNudlist[i].Value / AearRankSet[i].ColMaxCount)) + 1);
            //    }
            //}
            //catch
            //{ }
        }
        public bool GetSheetOverStatus()
        {
            if (label11.Text == "满环")
            {
                return true;
            }
            return false;
        }

        public void UpdateClearStatusValue()
        {
            for (int i = 0; i < ContinuousNudlist.Count; i++)
            {
                PreEndNudlist[i].Value = ContinuousNudlist[i].Value;
                TempContinuousNudlist[i].Value = ContinuousNudlist[i].Value;
            }
        }
        public void SetParmeter(List<cSingleAreaRankSetting> tmp)
        {
            for (int i = 0; i < tmp.Count; i++)
            {
                int MaxRowCount = 1000000;
                int MaxColCount = 100000;
                SheetName t = SheetName.Sheet1;
                try
                {
                    try
                    {
                        t = (SheetName)Enum.Parse(typeof(SheetName), tmp[i].SheetName);
                    }
                    catch
                    { }
                    switch (t)
                    {
                        case SheetName.Sheet1:
                            {
                                if (GlobalTool.SheetAreaCollectIni.Sheet1AearSettingCollection != null)
                                {
                                    if (GlobalTool.SheetAreaCollectIni.Sheet1AearSettingCollection.Count > 0)
                                    {
                                        MaxColCount = GlobalTool.SheetAreaCollectIni.Sheet1AearSettingCollection[i].ColMaxCount;
                                        MaxRowCount = GlobalTool.SheetAreaCollectIni.Sheet1AearSettingCollection[i].RowMaxCount;
                                    }
                                }
                                break;
                            }
                        case SheetName.Sheet2:
                            {
                                if (GlobalTool.SheetAreaCollectIni.Sheet2AearSettingCollection != null)
                                {
                                    if (GlobalTool.SheetAreaCollectIni.Sheet2AearSettingCollection.Count > 0)
                                    {
                                        MaxColCount = GlobalTool.SheetAreaCollectIni.Sheet2AearSettingCollection[i].ColMaxCount;
                                        MaxRowCount = GlobalTool.SheetAreaCollectIni.Sheet2AearSettingCollection[i].RowMaxCount;
                                    }
                                }
                                break;
                            }
                        case SheetName.Sheet3:
                            {
                                if (GlobalTool.SheetAreaCollectIni.Sheet3AearSettingCollection != null)
                                {
                                    if (GlobalTool.SheetAreaCollectIni.Sheet3AearSettingCollection.Count > 0)
                                    {
                                        MaxColCount = GlobalTool.SheetAreaCollectIni.Sheet3AearSettingCollection[i].ColMaxCount;
                                        MaxRowCount = GlobalTool.SheetAreaCollectIni.Sheet3AearSettingCollection[i].RowMaxCount;
                                    }
                                }
                                break;
                            }
                        case SheetName.Sheet4:
                            {
                                if (GlobalTool.SheetAreaCollectIni.Sheet4AearSettingCollection != null)
                                {
                                    if (GlobalTool.SheetAreaCollectIni.Sheet4AearSettingCollection.Count > 0)
                                    {
                                        MaxColCount = GlobalTool.SheetAreaCollectIni.Sheet4AearSettingCollection[i].ColMaxCount;
                                        MaxRowCount = GlobalTool.SheetAreaCollectIni.Sheet4AearSettingCollection[i].RowMaxCount;
                                    }
                                }
                                break;
                            }
                        case SheetName.GLPAK:
                            {
                                if (GlobalTool.SheetAreaCollectIni.SheetAearSettingCollection_Unload != null)
                                {
                                    if (GlobalTool.SheetAreaCollectIni.SheetAearSettingCollection_Unload.Count > 0)
                                    {
                                        MaxColCount = GlobalTool.SheetAreaCollectIni.SheetAearSettingCollection_Unload[i].ColMaxCount;
                                        MaxRowCount = GlobalTool.SheetAreaCollectIni.SheetAearSettingCollection_Unload[i].RowMaxCount;
                                    }
                                }
                                break;
                            }
                    }
                }
                catch
                { }

                try
                {
                    CColNudlist[i].Value = tmp[i].ContinuousColCount;
                    CRowNudlist[i].Value = tmp[i].ContinuousRowCount;
                }
                catch
                { }
                cblist[i].Text = tmp[i].RankName;
                try
                {
                    if (AearRankSet.Count >= 0)
                    {
                        if (GlobalTool.SysIni.UnLoadMode1 == false)
                        {
                            //ContinuousNudlist[i].Value = AearRankSet[i].ColMaxCount * (CRowNudlist[i].Value - 1) + CColNudlist[i].Value;
                            //PreEndNudlist[i].Value = ContinuousNudlist[i].Value - 1;
                        }
                        else
                        {
                            ContinuousNudlist[i].Maximum = AearRankSet[i].ColMaxCount * AearRankSet[i].RowMaxCount + 1;
                            PreEndNudlist[i].Maximum = AearRankSet[i].ColMaxCount * AearRankSet[i].RowMaxCount + 1;
                            ContinuousNudlist[i].Value = tmp[i].NextContinuousCount;
                            // PreEndNudlist[i].Value = tmp[i].NextContinuousCount ;


                            PreContinuousNudlist[i] = tmp[i].NextContinuousCount;
                        }
                    }
                    else
                    {
                        ContinuousNudlist[i].Value = tmp[i].NextContinuousCount;
                        // PreEndNudlist[i].Value = tmp[i].NextContinuousCount;

                    }
                }
                catch
                { }
                pbxlist[i].Text = tmp[i].Final.ToString();
                pbxlist[i].BackColor = pbxlist[i].Text == "0" ? Color.Green : Color.Red;

                //label11.BackColor= pbxlist
                try
                {
                    for (int n = 0; n < tmp.Count; n++)
                    {
                        if (tmp[n].Final == 1)
                        {
                            label11.Text = "满环";
                            label11.BackColor = Color.Red;
                            break;
                        }
                    }
                    //  label13.Text = tmp[i].TotalCount.ToString();
                }
                catch
                { }
            }
        }

        private void SheetRank_Load(object sender, EventArgs e)
        {
            List<cSingleAreaRankSetting> tmp = new List<cSingleAreaRankSetting>();
            //IAutomationDevice.mGlobal.ToTryLoad<List<cSingleAreaRankSetting>>(ref  tmp, Application.StartupPath +"\\"+ label1.Text + ".xml");
            //  IAutomationDevice.mGlobal.ToTryLoad<List<cSingleAreaRankSetting>>(ref  tmp, "C:\\LIV\\Config\\" + label1.Text + ".xml");
            //SetParmeter(tmp);
            // ChangeDefultStatus();
            string sheetname1 = "";
            switch (label1.Text)
            {
                case "收纳1":
                    {
                        sheetname1 = SheetName.Sheet1.ToString();
                        break;
                    }
                case "收纳2":
                    {
                        sheetname1 = SheetName.Sheet2.ToString();
                        break;
                    }
                case "收纳3":
                    {
                        sheetname1 = SheetName.Sheet3.ToString();
                        break;
                    }
                case "收纳4":
                    {
                        sheetname1 = SheetName.Sheet4.ToString();
                        break;
                    }
                default:
                    {
                        sheetname1 = SheetName.GLPAK.ToString();
                        break;
                    }
            }

        }
        public int GetAreaStatus(eAreaNameType tmp)
        {
            int Status = 0;
            switch (tmp)
            {
                case eAreaNameType.区域1:
                    {
                        Status = Convert.ToInt16(label2.Text);

                        break;
                    }
                case eAreaNameType.区域2:
                    {
                        Status = Convert.ToInt16(label3.Text);
                        break;
                    }
                case eAreaNameType.区域3:
                    {
                        Status = Convert.ToInt16(label4.Text);
                        break;
                    }
                case eAreaNameType.区域4:
                    {
                        Status = Convert.ToInt16(label5.Text);
                        break;
                    }
                case eAreaNameType.区域5:
                    {
                        Status = Convert.ToInt16(label6.Text);
                        break;
                    }
                case eAreaNameType.区域6:
                    {
                        Status = Convert.ToInt16(label7.Text);
                        break;
                    }
                case eAreaNameType.区域7:
                    {
                        Status = Convert.ToInt16(label8.Text);
                        break;
                    }
                case eAreaNameType.区域8:
                    {
                        Status = Convert.ToInt16(label9.Text);
                        break;
                    }
            }
            return Status;

        }
        public void ChangeStatus(eAreaNameType tmp, int Status)
        {
            switch (tmp)
            {
                case eAreaNameType.区域1:
                    {
                        label2.Text = Status.ToString();
                        label2.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
                case eAreaNameType.区域2:
                    {
                        label3.Text = Status.ToString();
                        label3.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
                case eAreaNameType.区域3:
                    {
                        label4.Text = Status.ToString();
                        label4.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
                case eAreaNameType.区域4:
                    {
                        label5.Text = Status.ToString();
                        label5.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
                case eAreaNameType.区域5:
                    {
                        label6.Text = Status.ToString();
                        label6.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
                case eAreaNameType.区域6:
                    {
                        label7.Text = Status.ToString();
                        label7.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
                case eAreaNameType.区域7:
                    {
                        label8.Text = Status.ToString();
                        label8.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
                case eAreaNameType.区域8:
                    {
                        label9.Text = Status.ToString();
                        label9.BackColor = Status == 1 ? Color.Red : Color.Green;
                        break;
                    }
            }
        }

        private void nud_ContinuousCol_8_ValueChanged(object sender, EventArgs e)
        {
            //List<cSingleAreaRankSetting> tmp = GetParmeter();

            //new Task(new Action(() =>
            //{
            //    try
            //    {
            //        // IAutomationDevice.mGlobal.TryToSave<List<cSingleAreaRankSetting>>(tmp, Application.StartupPath + "\\" + label1.Text + ".xml");
            //       // IAutomationDevice.mGlobal.TryToSave<List<cSingleAreaRankSetting>>(tmp, "C:\\LIV\\Config\\" + label1.Text + ".xml");
            //    }
            //    catch
            //    { }
            //})).Start();
        }

        private void nud_PreValueChange(object sender, EventArgs e)
        {
            //List<cSingleAreaRankSetting> tmp = GetParmeter();

            //new Task(new Action(() =>
            //{
            //    try
            //    {
            //        // IAutomationDevice.mGlobal.TryToSave<List<cSingleAreaRankSetting>>(tmp, Application.StartupPath + "\\" + label1.Text + ".xml");
            //        IAutomationDevice.mGlobal.TryToSave<List<cSingleAreaRankSetting>>(tmp, "C:\\LIV\\Config\\" + label1.Text + ".xml");
            //    }
            //    catch
            //    { }
            //})).Start();

        }

        private void label2_DoubleClick(object sender, EventArgs e)
        {
            return;
            Label tmp = (Label)sender;
            string sheetname1 = "";
            switch (label1.Text)
            {
                case "收纳1":
                    {
                        sheetname1 = SheetName.Sheet1.ToString();
                        break;
                    }
                case "收纳2":
                    {
                        sheetname1 = SheetName.Sheet2.ToString();
                        break;
                    }
                case "收纳3":
                    {
                        sheetname1 = SheetName.Sheet3.ToString();
                        break;
                    }
                case "收纳4":
                    {
                        sheetname1 = SheetName.Sheet4.ToString();
                        break;
                    }
                default:
                    {
                        sheetname1 = SheetName.GLPAK.ToString();
                        break;
                    }
            }
            int i = pbxlist.IndexOf(tmp);
            if (tmp.Text == "0")
            {
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), sheetname1 + "_区域" + (i + 1))] = 1;
                tmp.Text = "1";
                tmp.BackColor = Color.Red;
            }
            else
            {
                WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), sheetname1 + "_区域" + (i + 1))] = 0;
                tmp.Text = "0";
                tmp.BackColor = Color.Green;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        public void AddCount()
        {
            try
            {
                long Count = 0;// = Convert.ToInt64(label13.Text);
                Count++;
                //label13.Text = (Count).ToString();
            }
            catch
            { }
        }
        public void ResetUI()
        {
            try
            {
                //label13.Text = "0";
                foreach (Control item in this.Controls)
                {
                    if (item is NumericUpDown)
                    {
                        ((NumericUpDown)item).Value = 1;
                    }
                }
            }
            catch
            { }
            try
            {
                for (int i = 0; i < PreEndNudlist.Count; i++)
                    PreEndNudlist[i].Value = 1;
            }
            catch
            { }
            try
            {
                for (int i = 0; i < pbxlist.Count; i++)
                {
                    try
                    {
                        string sheetname1 = "";
                        switch (label1.Text)
                        {
                            case "收纳1":
                                {
                                    sheetname1 = SheetName.Sheet1.ToString();
                                    break;
                                }
                            case "收纳2":
                                {
                                    sheetname1 = SheetName.Sheet2.ToString();
                                    break;
                                }
                            case "收纳3":
                                {
                                    sheetname1 = SheetName.Sheet3.ToString();
                                    break;
                                }
                            case "收纳4":
                                {
                                    sheetname1 = SheetName.Sheet4.ToString();
                                    break;
                                }
                            default:
                                {
                                    sheetname1 = SheetName.GLPAK.ToString();
                                    break;
                                }
                        }
                        WorkFlow.FinPlaceIndex[(SheetAreaName)Enum.Parse(typeof(SheetAreaName), sheetname1 + "_区域" + (i + 1))] = 0;
                        pbxlist[i].Text = "0";
                        pbxlist[i].BackColor = Color.Green;
                    }
                    catch
                    { }

                }
            }
            catch
            { }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        public void SetEnable(bool falge)
        {
            for (int i = 0; i < ContinuousNudlist.Count; i++)
            {
                TempContinuousNudlist[i].Enabled = falge;
                ContinuousNudlist[i].Enabled = falge;
                //  PreEndNudlist[i].Enabled = falge;
                CColNudlist[i].Enabled = falge;
                CRowNudlist[i].Enabled = falge;
                // button1.Enabled = falge;
            }
        }

        private void Prenud_ValueChanged(object sender, EventArgs e)
        {
            if (GlobalTool.SysIni.UnLoadMode1 == false)
                return;
            try
            {
                if (((NumericUpDown)sender).Value > ((NumericUpDown)sender).Maximum - 1)
                {
                    if (GlobalTool.RunStatus != MachineRunStatu.Running)
                    {
                        MyMessageBox.Show("Please Input Correct Number[1~" + (((NumericUpDown)sender).Maximum - 1).ToString() + "]");
                        ((NumericUpDown)sender).Value = PreContinuousNudlist[Convert.ToInt16(((NumericUpDown)sender).Tag)];
                        return;
                    }
                }
                for (int i = 0; i < ContinuousNudlist.Count; i++)
                {

                    if (ContinuousNudlist[i] == ((NumericUpDown)sender))
                    {
                        double ColMaxCount = AearRankSet[i].ColMaxCount;
                        double ColCount = (double)Math.Floor((double)(((NumericUpDown)sender)).Value % ColMaxCount);
                        if ((decimal)Math.Floor((double)(((NumericUpDown)sender)).Value % ColMaxCount) == 0)
                        {
                            ColCount = ColMaxCount;

                        }
                        CColNudlist[i].Value = (decimal)ColCount == 0 ? 1 : (decimal)ColCount;
                        if (((double)(((NumericUpDown)sender)).Value / ColMaxCount) > AearRankSet[i].RowMaxCount)
                        {
                            CRowNudlist[i].Value = 1;
                            pbxlist[i].Text = "1";
                            pbxlist[i].BackColor = Color.Red;
                        }
                        else
                        {
                            pbxlist[i].Text = "0";
                            pbxlist[i].BackColor = Color.Green;
                            CRowNudlist[i].Value = ((decimal)Math.Ceiling(((double)(((NumericUpDown)sender)).Value / ColMaxCount)) == 0) ? 1 : ((decimal)Math.Ceiling(((double)(((NumericUpDown)sender)).Value / ColMaxCount)));
                            PreContinuousNudlist[i] = (int)((NumericUpDown)sender).Value;
                        }
                    }
                }
            }
            catch (Exception exp)
            { }
        }


        private void TempPrenud_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown nud = (NumericUpDown)sender;
            int Index = Convert.ToInt32(nud.Tag);
            ContinuousNudlist[Index].Value = nud.Value;
        }

        private void label11_DoubleClick(object sender, EventArgs e)
        {
            if (label11.Text == "未满")
            {
                bool isenabel = false;
                for (int i = 0; i < pbxlist.Count; i++)
                {
                    if (pbxlist[i].Text == "1")
                    {
                        isenabel = true;
                    }
                }
                if (isenabel == false)
                    return;
                label11.Text = "满环";
                label11.BackColor = Color.Red;
            }
            else
            {
                if (label11.Text == "满环")
                {
                    ResetUI();
                    label11.Text = "未满";
                    label11.BackColor = Color.Green;
                }
            }
        }

        private void button_ResetData_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("是否清空当前Sheet位置？", "", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                ResetUI();
                GlobalTool.LogView.LogInfor(label1.Text + " 清空当前Sheet位置！", label1.Text + " Clean Current Sheet Pos", Color.Black);
            }
        }
    }
}
