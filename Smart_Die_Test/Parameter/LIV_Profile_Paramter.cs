using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Smart_Die_Test
{
    public enum AlignerStartDir
    {
        ForwordToRevse,
        RevseToForword,
    }
    public enum AlignerMode
    {
        StopMaxValue,
        StopThreshold,
        StopThresholdDuringFindMax,
    }
    public class AlignerParameter
    {
        public AxisNameType AlignerAxis { set; get; }
        public double Range { set; get; }
        public double Step { set; get; }
        public AlignerStartDir Dir { set; get; }

    }
   
    public class LIV_Profile_Paramter
    {
        [Browsable(false)]
        public string CouplingRawDataPath { get { return _CouplingRawDataPath; } set { _CouplingRawDataPath = value; } }
        public string _CouplingRawDataPath = "D:\\CouplingData ";
        [Browsable(false)]
        [Category("01.测试台配置")]
        [DisplayName("04.光谱数据路径")]
        [EditorAttribute(typeof(SelectPathDialog), typeof(UITypeEditor))]
        public string OSAdataPath { get; set; }
        [Browsable(false)]
        [Category("01.测试台配置")]
        [DisplayName("09.汇总数据保存路径")]
        [EditorAttribute(typeof(SelectPathDialog), typeof(UITypeEditor))]
        public string RawDataSavePath { get; set; }
        [Browsable(false)]
        [Category("01.测试台配置")]
        [DisplayName("10.是否使用默认的保存路径")]
        public bool IsUseDefutRawDataPath { get { return _IsUseDefutRawDataPath; } set { _IsUseDefutRawDataPath = value; } }
        private bool _IsUseDefutRawDataPath = false;

        #region Tec
        private double _TecRange = 0.2;
        [Category("02.TEC配置")]
        [DisplayName("01.TEC控制范围")]
        public double TECRange
        { get { return _TecRange; } set { _TecRange = value; } }
        #endregion

       
    }
    public class SelectPathDialog : UITypeEditor
    {

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            try
            {
                IWindowsFormsEditorService edsvc = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
                if (edsvc != null)
                {
                    FolderBrowserDialog op = new FolderBrowserDialog();
                    op.ShowDialog();
                    return op.SelectedPath;
                }
            }
            catch (Exception e)
            {
                return "";
            }
            return value;
        }

        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {

            return UITypeEditorEditStyle.Modal;

        }
    }
    public class SelectDirDialog : UITypeEditor
    {

        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            try
            {
                IWindowsFormsEditorService edsvc = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
                if (edsvc != null)
                {
                    OpenFileDialog op = new OpenFileDialog();
                    op.ShowDialog();
                    return op.FileName;
                }
            }
            catch (Exception e)
            {
                return "";
            }
            return value;
        }
        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {

            return UITypeEditorEditStyle.Modal;

        }
    }
}
