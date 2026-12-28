using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class frmSetting : Form
    {
        public static Object Obj = new object();
        
        private bool _IsAUTOsAVE = true;
        void SetPropertyVisibility(object obj, string propertyName, bool visible)
        {
            Type type = typeof(BrowsableAttribute);
            PropertyDescriptorCollection props = TypeDescriptor.GetProperties(obj);
            AttributeCollection attrs = props[propertyName].Attributes;
            FieldInfo fld = type.GetField("browsable", BindingFlags.Instance | BindingFlags.NonPublic);
            fld.SetValue(attrs[type], visible);
        }
        void SetPropertyReadOnly(object obj, string propertyName, bool readOnly)
        {
            Type type = typeof(System.ComponentModel.ReadOnlyAttribute);
            PropertyDescriptorCollection props = TypeDescriptor.GetProperties(obj);
            AttributeCollection attrs = props[propertyName].Attributes;
            FieldInfo fld = type.GetField("isReadOnly", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.CreateInstance);
            fld.SetValue(attrs[type], readOnly);
        }
        public frmSetting(string title, object parmSetting, string SaveAddress,bool IsAutoSave=true,bool IsVisableProperty=false,string DisVisableItemPath="")
        {
            InitializeComponent();
            this.Text = title;
            pgGrid.SelectedObject = parmSetting;
            pgGrid.Tag = SaveAddress;
            if (IsVisableProperty)
            {
                if (DisVisableItemPath != "")
                {
                    if (System.IO.File.Exists(DisVisableItemPath))
                    {
                        string[] item = System.IO.File.ReadAllLines(DisVisableItemPath);
                        for(int i=0;i<item.Length;i++)
                        {
                            try
                            {
                                SetPropertyVisibility(pgGrid.SelectedObject, item[i], false);
                                pgGrid.Refresh();
                            }
                            catch { }
                        }
                    }
                }
            }
            _IsAUTOsAVE = IsAutoSave;
            var item1 = pgGrid.SelectedObject;
            
            if (IsAutoSave == false)
                btnSave.Text = "Confirm";
            else
                btnSave.Text = "Save";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_IsAUTOsAVE == false)
            {
                Obj = pgGrid.SelectedObject;
                this.Close();
            }
            else
            {
                try
                {
                    STE.Common.XML.XMLHelper.Serializer(pgGrid.Tag.ToString(), pgGrid.SelectedObject, pgGrid.SelectedObject.GetType());
                    MyMessageBox.Show("Success");
                    this.Close();
                }
                catch (Exception ex)
                {

                    MyMessageBox.Show("Save Config Failed!" + ex.Message);
                }
            }
        }

        private void pgGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
          
        }

        private void frmSetting_Load(object sender, EventArgs e)
        {
            UpdateDisplayName();
        }

        public Dictionary<string, string> DisplayNameTranslate { get; set; }
        public Dictionary<string, string> OrgDisplayName = new Dictionary<string, string>();
        public void UpdateDisplayName()
        {
            OrgDisplayName.Clear();
            DisplayNameTranslate = new Dictionary<string, string>();
            DisplayNameTranslate.Add("00.SMU Choice/源表选择", "00.SMU Choice");
            DisplayNameTranslate.Add("01.SMU Type/源表类型", "01.SMU Type");

            DisplayNameTranslate.Add("01.视觉配置", "01.Vision Setting");
            DisplayNameTranslate.Add("00.通信模式", "00.Communication Mode");
            DisplayNameTranslate.Add("01.相机通信IP", "01. Camera communication IP");
            DisplayNameTranslate.Add("02.参数通信端口", "02. Parameter communication port");
            DisplayNameTranslate.Add("03.上料相机通信端口", "03.LoadCamera communication port");
            DisplayNameTranslate.Add("05.右前相机通信端口", "05.RightFrontCamera communication port");
            DisplayNameTranslate.Add("06.左前识别相机通信端口", "06.LeftFrontCamera communication port");
            DisplayNameTranslate.Add("07.下料相机通信端口", "07.UnLoadCamera communication port");
            DisplayNameTranslate.Add("08.右后相机通信端口", "08.RightRearCamera communication port");
            DisplayNameTranslate.Add("09.左后相机通信端口", "09.LeftRearCamera communication port");
            DisplayNameTranslate.Add("10.下相机通信端口", "10.DownCamera communication port");
            DisplayNameTranslate.Add("11.视觉电脑的用户名称", "11.User Name for visual computer");
            DisplayNameTranslate.Add("12.视觉电脑的用户密码", "12.User Name for visual computer");

            DisplayNameTranslate.Add("02.报警检测", "02.Alarm Detection");
            DisplayNameTranslate.Add("01.是否启用真空 氮气 压缩空气检测", "01.Enable vacuum nitrogen compressed air detection");
            DisplayNameTranslate.Add("02.是否启用 露点及冷水箱检测", "02.Enable dew point and cold water tank detection");
            DisplayNameTranslate.Add("03.漏液检查是否取反", "03.Leakage check input signal level reversed");
            DisplayNameTranslate.Add("04.是否启用门报警", "04.Enable door alarm");

            DisplayNameTranslate.Add("05.输入输出配置", "05.I/O configuration");
            DisplayNameTranslate.Add("01.输入配置", "01.input configuration");
            DisplayNameTranslate.Add("02.输出配置", "02.output configuration");


            DisplayNameTranslate.Add("06.光谱仪设定", "06. Spectrometer setting");
            DisplayNameTranslate.Add("01.光谱仪设定", "01. Spectrometer setting");



            DisplayNameTranslate.Add("02.TEC控制范围", "02. TEC control range");
            DisplayNameTranslate.Add("03.TEC监控", "03. Enable TEC Watch");
            DisplayNameTranslate.Add("04.启动检测时间(s)", "04. Start detection time (s)");
            DisplayNameTranslate.Add("05.检测范围", "05. Scope of Detection");


            DisplayNameTranslate.Add("09.探针压力监测", "09. Probe pressure monitoring");
            DisplayNameTranslate.Add("01.串口设定", "01.Serial port settings");
            DisplayNameTranslate.Add("02.启用探针压力", "02. Enable probe pressure monitoring");

            DisplayNameTranslate.Add("10.光源控制器配置", "10. Light source controller configuration");
            DisplayNameTranslate.Add("01.控制器配置", "01.controller configuration");
            DisplayNameTranslate.Add("02.相机光源配置", "01.Light source For Camera configuration");


            DisplayNameTranslate.Add("11.轴卡设定", "11.Axis configuration");
            DisplayNameTranslate.Add("01.配置1参数路径", "01.Axis  configuration File1");
            DisplayNameTranslate.Add("02.配置2参数路径", "01.Axis configuration File2");
            DisplayNameTranslate.Add("03.配置2参数路径", "01.Axis configuration File3");

            DisplayNameTranslate.Add("12.机台配置", "12.Machine configuration");
            DisplayNameTranslate.Add("01.使用温湿度仪器", "01.Enable temperature and humidity instrument");
            DisplayNameTranslate.Add("02.温湿度仪器串口", "02.Temperature and humidity instrument serial port");
            DisplayNameTranslate.Add("03.温湿度仪器地址", "03.Address of temperature and humidity instrument");
            DisplayNameTranslate.Add("04.启动温度报警", "04.Enable temperature alarm");
            DisplayNameTranslate.Add("05.温度报警值上限", "05.Upper limit of temperature alarm value");
            DisplayNameTranslate.Add("06.温度报警值下限", "06.Downer limit of temperature alarm value");
            DisplayNameTranslate.Add("07.启动湿度报警", "07.Enable humidity alarm");
            DisplayNameTranslate.Add("08.湿度报警值上限", "08.Upper limit of humidity alarm value");
            DisplayNameTranslate.Add("09.湿度报警值下限", "09.Downer limit of humidity alarm value");
            DisplayNameTranslate.Add("10.温湿度记录周期(s)", "10.Temperature and humidity recording cycle (s)");
            DisplayNameTranslate.Add("11.热忱温度记录周期(s)", "11.Enthusiastic temperature recording cycle (s)");


            DisplayNameTranslate.Add("13.温湿度Log 数据库表", "13. Temperature and Humidity Log Database Table");
            DisplayNameTranslate.Add("本地数据库链接信息", "Local database link information");

            DisplayNameTranslate.Add("17.PLimit配置", "17. PLimit configuration");
            DisplayNameTranslate.Add("01.启用PLimit监控", "01. Enable PLimit monitoring");
            DisplayNameTranslate.Add("02.PLimit监控地址", "02. PLimit monitoring address");



            DisplayNameTranslate.Add("18.机台切换版配置", "18.Machine Switching Version Configuration");
            DisplayNameTranslate.Add("1.启用切换版", "1.Enable Switch Version");
            DisplayNameTranslate.Add("2.切换版配置", "2.Switching Version Configuration");
            DisplayNameTranslate.Add("3.前光Pd通道", "3.Front light Pd channel");
            DisplayNameTranslate.Add("4.FFV Pd通道", "4.FFV Pd channel");
            DisplayNameTranslate.Add("5.FFH Pd通道", "5.FFH Pd channel");




            DisplayNameTranslate.Add("19.机台扫码MES服务", "19. Machine scanning MES service");
            DisplayNameTranslate.Add("1.启用MES服务", "1. Enable MES service");
            DisplayNameTranslate.Add("2.数据库地址", "2. DataBase DataSource");





            DisplayNameTranslate.Add("20.右平台矩阵开关", "20. Right platform matrix switch");
            DisplayNameTranslate.Add("01.启用切换", "01. Enable switching");
            DisplayNameTranslate.Add("02.右平台矩阵开关地址", "02. Right platform matrix switch address");
            DisplayNameTranslate.Add("03.右LD通道", "03. Right ld channel");
            DisplayNameTranslate.Add("04.右EA通道", "04. Right EA channel");
            DisplayNameTranslate.Add("05.右SOA通道", "05. Right SOA channel");
            DisplayNameTranslate.Add("06.右负极通道", "06. Right negative channel");
            DisplayNameTranslate.Add("07.右左探针", "07. Right left probe");
            DisplayNameTranslate.Add("08.右中探针", "08. Right Mid probe");
            DisplayNameTranslate.Add("09.右右探针", "09. Right Right probe");
            DisplayNameTranslate.Add("10.右弹簧针负极", "10. Negative pole of right spring needle");
            DisplayNameTranslate.Add("11.右前TO-正极", "11.Right front TO positive pole");
            DisplayNameTranslate.Add("12.右前TO-负极", "12.Right front TO negative pole");
            DisplayNameTranslate.Add("13.右后TO-正极", "13.Right Rear TO positive pole");
            DisplayNameTranslate.Add("14.右后TO-负极", "14.Right Rear TO negative pole");
            DisplayNameTranslate.Add("15.右前光-Pd开关号", "15.Right front light Pd switch number");
            DisplayNameTranslate.Add("16.右FFH-Pd开关号", "16.Right FFH-Pd switch number");
            DisplayNameTranslate.Add("17.右FFV-Pd开关号", "17.Right FFV-Pd switch number");



            DisplayNameTranslate.Add("21.左平台矩阵开关", "21. Left platform matrix switch");
            //  DisplayNameTranslate.Add("01.启用切换", "01. Enable switching");
            DisplayNameTranslate.Add("02.左平台矩阵开关地址", "02. Left platform matrix switch address");
            DisplayNameTranslate.Add("03.左LD通道", "03. Left ld channel");
            DisplayNameTranslate.Add("04.左EA通道", "04. Left EA channel");
            DisplayNameTranslate.Add("05.左SOA通道", "05. Left SOA channel");
            DisplayNameTranslate.Add("06.左负极通道", "06. Left negative channel");
            DisplayNameTranslate.Add("07.左-左探针", "07. Left left probe");
            DisplayNameTranslate.Add("08.左-中探针", "08. Left mid probe");
            DisplayNameTranslate.Add("09.左-右探针", "09. Left right probe");
            //  DisplayNameTranslate.Add("10.右弹簧针负极", "01. Enable switching");
            DisplayNameTranslate.Add("11.右TO1-正极", "11. Right TO1- positive pole");
            DisplayNameTranslate.Add("12.右TO1-负极", "12. Right TO1- Negative pole");
            DisplayNameTranslate.Add("13.右TO2-正极", "13. Right TO2- positive pole");
            DisplayNameTranslate.Add("14.右TO2-负极", "14. Right TO2- Negative pole");


            DisplayNameTranslate.Add("14.扫码枪设定", "14. Scan code gun setting");


            DisplayNameTranslate.Add("17.螺丝批设定", "17.Screwdriver setting");

            foreach (PropertyInfo Item in (pgGrid.SelectedObject).GetType().GetProperties())
            {
                PropertyInfo propertyInfo = GlobalTool.EquipSetting.GetType().GetProperty(Item.Name);
                DisplayNameAttribute displayAttribute = (DisplayNameAttribute)propertyInfo.GetCustomAttribute(typeof(DisplayNameAttribute), false);

                if (displayAttribute != null)
                {
                    var displayName = displayAttribute.DisplayName;
                    OrgDisplayName.Add(Item.Name, displayName);
                }
            }
            foreach (PropertyInfo Item in (pgGrid.SelectedObject).GetType().GetProperties())
            {
                PropertyDescriptorCollection appSetingAttributes = TypeDescriptor.GetProperties((EquipmentSetting)pgGrid.SelectedObject);
                Type displayType = typeof(DisplayNameAttribute);
                FieldInfo fieldInfo1 = displayType.GetField("_displayName", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.CreateInstance);
                if (Properties.Settings.Default.DefaultLanguage != "en")
                {
                    fieldInfo1.SetValue(appSetingAttributes[Item.Name].Attributes[displayType], OrgDisplayName[Item.Name]);
                }
                else
                {
                    fieldInfo1.SetValue(appSetingAttributes[Item.Name].Attributes[displayType], DisplayNameTranslate.ContainsKey(OrgDisplayName[Item.Name]) ? DisplayNameTranslate[OrgDisplayName[Item.Name]] : OrgDisplayName[Item.Name]);
                }
            }

        }
    }
}
