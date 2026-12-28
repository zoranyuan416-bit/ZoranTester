using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Smart_Die_Test.FrmWafflePackParameters;

namespace Smart_Die_Test
{
    public partial class FrmWafflePackParameters : Form
    {
        private GrenralWafflePackParameter grenralWafferPackParameter = new GrenralWafflePackParameter();
        public enum eWafflePack 
        {
            Load=0,
            UnLoad=1,
            NG=2
        }
        List<ucSheetSetting> WafflePacks = new List<ucSheetSetting>();

        public FrmWafflePackParameters()
        {
            InitializeComponent();
            WafflePacks.Clear();
            WafflePacks.Add(ucSheetSetting1);
            WafflePacks.Add(ucSheetSetting2);
            WafflePacks.Add(ucSheetSetting3);
            WafflePacks.Add(ucSheetSetting4);
            WafflePacks.Add(ucSheetSetting5);
            WafflePacks.Add(ucSheetSetting6);
        }
        public eWafflePack WaffleType
        {
            get 
            {
                eWafflePack tmp=(eWafflePack)Enum.Parse(typeof(eWafflePack), comboBox2.Text);
                bool lret = false;
                if (tmp == eWafflePack.Load)
                {
                    lret = true;                 
                }
                ucSheetSetting1.IsLoad = lret;
                ucSheetSetting2.IsLoad = lret;
                ucSheetSetting3.IsLoad = lret;
                ucSheetSetting4.IsLoad = lret;
                ucSheetSetting5.IsLoad = lret;
                ucSheetSetting6.IsLoad = lret;
                return tmp;
            }
        }

        public int _RingLight { get { return Convert.ToInt32(txt_RingLight.Text); } }
        public int _PointLight { get { return Convert.ToInt32(txt_PointLight.Text); } }
        public int _ExposureTime { get { return Convert.ToInt32(txt_ExposureTime.Text); } }
        public double _CameraLocationZ { get { return Convert.ToDouble(txt_CameraLocationZ.Text); } }

        private void FrmWafflePackParameters_Load(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(Enum.GetNames(typeof(eWafflePack)));
            comboBox2.SelectedIndex = 0;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            UpdateUIToConfig();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            InputWaffleName input = new InputWaffleName();
            input.ShowDialog();
            if (input.change)
            {
                string _Name = input.name ;
                var _Type = (eWafflePack)Enum.Parse(typeof(eWafflePack), input.type);

                grenralWafferPackParameter.singleWafflePackParameters.Add(new SingleWafflePackParameter() { Name = _Name, WaffleType = _Type });
                IAutomationDevice.mGlobal.TryToSave<GrenralWafflePackParameter>(grenralWafferPackParameter, GlobalTool.WafflePackConfigFilPath);


                comboBox2.SelectedIndex = (int)_Type;
            }

        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Is u Need Remove [{comboBox1.Text}] Parameters?", "Tips", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                SingleWafflePackParameter currentProduct = grenralWafferPackParameter.singleWafflePackParameters.Find(x => x.ToString() == $"{comboBox1.Text}");
                comboBox1.Items.Remove(comboBox1.Text);
                grenralWafferPackParameter.singleWafflePackParameters.Remove(currentProduct);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            UpdateUIToConfig();
            if (IAutomationDevice.mGlobal.TryToSave<GrenralWafflePackParameter>(grenralWafferPackParameter, GlobalTool.WafflePackConfigFilPath))
            {
                MessageBox.Show("Config Save Sucessfully!");
            }
            else
            {
                MessageBox.Show("Config Save UnSucessfully!");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateConfigToUI();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            if (System.IO.File.Exists(GlobalTool.WafflePackConfigFilPath))
            {
                if (IAutomationDevice.mGlobal.ToTryLoad<GrenralWafflePackParameter>(ref grenralWafferPackParameter, GlobalTool.WafflePackConfigFilPath))
                {
                    for (int i = 0; i < grenralWafferPackParameter.singleWafflePackParameters.Count; i++)
                    {
                        if (grenralWafferPackParameter.singleWafflePackParameters[i].WaffleType==WaffleType)
                        {
                            comboBox1.Items.Add(grenralWafferPackParameter.singleWafflePackParameters[i]);
                        }
                    }
                }
            }
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            if (comboBox2.Text== "UnLoad")
            {
                groupBox2.Visible = true;
            }
            else
            {
                groupBox2.Visible = false;
            }
        }
        private void UpdateUIToConfig()
        {
            SingleWafflePackParameter currentProduct = grenralWafferPackParameter.singleWafflePackParameters.Find(e => e.ToString() == $"{comboBox1.Text}");
            currentProduct.WaffleType = WaffleType;
            currentProduct.CameraLocationZ = _CameraLocationZ;
            currentProduct.ExposureTime = _ExposureTime;
            currentProduct.PointLight = _PointLight;
            currentProduct.RingLight = _RingLight;
            currentProduct.UnLoadAirTime = Convert.ToInt32(txt_PutChipAirTime.Text);

            currentProduct.SheetAearSettingCollection.Clear();
            for (int i = 0; i < WafflePacks.Count; i++)
            {
                currentProduct.SheetAearSettingCollection.Add(WafflePacks[i].GetParameter());
            }
        }
        private void UpdateConfigToUI()
        {
            SingleWafflePackParameter currentProduct = grenralWafferPackParameter.singleWafflePackParameters.Find(e => e.ToString() ==$"{comboBox1.Text}");
            txt_CameraLocationZ.Text = currentProduct.CameraLocationZ.ToString();
            txt_ExposureTime.Text = currentProduct.ExposureTime.ToString();
            txt_PointLight.Text = currentProduct.PointLight.ToString();
            txt_RingLight.Text = currentProduct.RingLight.ToString();
            txt_PutChipAirTime.Text = currentProduct.UnLoadAirTime.ToString();

            ShowSheet();
            for (int i = 0; i < currentProduct.SheetAearSettingCollection.Count; i++)
            {
                WafflePacks[i].SetParameter(currentProduct.SheetAearSettingCollection[i]);
            }
        }
        private void ShowSheet()
        {
            ucSheetSetting1.Visible = false;
            ucSheetSetting2.Visible = false;
            ucSheetSetting3.Visible = false;
            ucSheetSetting4.Visible = false;
            ucSheetSetting5.Visible = false;
            ucSheetSetting6.Visible = false;
            switch (WaffleType)
            {
                case eWafflePack.Load:
                    ucSheetSetting1.Visible = true;
                    ucSheetSetting2.Visible = true;
                    ucSheetSetting3.Visible = true;
                    ucSheetSetting4.Visible = true;
                    ucSheetSetting5.Visible = true;
                    ucSheetSetting6.Visible = true;
                     break;
                case eWafflePack.UnLoad:
                    ucSheetSetting1.Visible = true;
                    ucSheetSetting2.Visible = true;
                    ucSheetSetting3.Visible = true;
                    ucSheetSetting4.Visible = true;
                    break;
                case eWafflePack.NG:
                    ucSheetSetting1.Visible = true;
                    ucSheetSetting2.Visible = true;
                    break;
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSheet();

        }
    }

    public class GrenralWafflePackParameter
    {
        public List<SingleWafflePackParameter> singleWafflePackParameters { set; get; } = new List<SingleWafflePackParameter>();

    }
    public class SingleWafflePackParameter
    {
        public override string ToString()
        {
            return $"{WaffleType}_{Name}";
        }
        public string Name { get; set; } = "Undefine";
        public eWafflePack WaffleType { get; set; } =  eWafflePack.Load;
        #region 0.布局
        private List<cSingleAearSetting> _SheetAearSettingCollection = new List<cSingleAearSetting>();
        public List<cSingleAearSetting> SheetAearSettingCollection { set { _SheetAearSettingCollection = value; } get { return _SheetAearSettingCollection; } }
        #endregion

        #region 1.视觉
        public int RingLight { get; set; } = 255;
        public int PointLight { get; set; } = 255;

        public int ExposureTime { get; set; } = 5000;

        public double CameraLocationZ { get; set; } = 0;
        #endregion

        #region 2.吹起延时
        public int UnLoadAirTime { get; set; }

        #endregion
    }
}
