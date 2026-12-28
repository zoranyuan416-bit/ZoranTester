using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Die_Test
{
    public class MultiLanguangeButtonText
    {

        /// <summary>
        /// 锁
        /// </summary>
        private static readonly object _lockObj = new object();

        /// <summary>
        /// MultiLanguageHelper实例
        /// </summary>
        private static MultiLanguangeButtonText _multiLanguangeButtonText;

        /// <summary>
        /// MultiLanguageHelper实例
        /// </summary>
        public static MultiLanguangeButtonText Instance
        {
            get
            {
                if (_multiLanguangeButtonText == null)
                {
                    lock (_lockObj)
                    {
                        if (_multiLanguangeButtonText == null)
                        {
                            _multiLanguangeButtonText = new MultiLanguangeButtonText();
                        }
                    }
                }

                return _multiLanguangeButtonText;
            }
        }

        private LanguageType _languageType = LanguageType.English;
        private Dictionary<string, string> _dicBtnText = new Dictionary<string, string>();

        protected MultiLanguangeButtonText()
        {
            var fields = typeof(MultiLanguangeButtonText).GetRuntimeFields().ToList();
            fields.ForEach(x =>
            {
                if (x.FieldType.Name == "String")
                {
                    if (!_dicBtnText.ContainsKey(x.Name))
                    {
                        _dicBtnText.Add(x.Name, x.GetValue(null).ToString());
                    }
                }
            });
        }

        /// <summary>
        /// 根据设定的语言来获取对应的内容
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetBtnText(string id)
        {
            string key = id; // nameof(id);
            switch (_languageType)
            {
                case LanguageType.Chinese:
                    break;
                case LanguageType.English:
                    key += "_en";
                    break;
                case LanguageType.Japanese:
                    key += "_ja";
                    break;
            }

            if (_dicBtnText.ContainsKey(key)) return _dicBtnText[key];

            return string.Empty;
        }

        public void SetLanguangeType(LanguageType languageType)
        {
            _languageType = languageType;
        }

        public const string MBT_Other = "其他"; // 其他
        protected const string MBT_Other_en = "Others"; // 其他
        protected const string MBT_Other_ja = "其他"; // 其他

        public const string MBT_StartOCRVerify = "开始OCR验证"; // 开始OCR验证
        public const string MBT_StartOCRVerify_en = "Start OCR Verify"; // 开始OCR验证
        public const string MBT_StartOCRVerify_ja = "开始OCR验证"; // 开始OCR验证

        public const string MBT_EndOCRVerify = "结束OCR验证"; // 结束OCR验证
        public const string MBT_EndOCRVerify_en = "End OCR Verify"; // 结束OCR验证
        public const string MBT_EndOCRVerify_ja = "结束OCR验证"; // 结束OCR验证

        public const string MBT_Start = "开   始"; // 开始
        public const string MBT_Start_en = "Start"; // 开始
        public const string MBT_Start_ja = "开   始"; // 开始

        public const string MBT_Pause = "暂   停"; // 暂停
        public const string MBT_Pause_en = "Pause"; // 暂停
        public const string MBT_Pause_ja = "暂停"; // 暂停

        public const string MBT_Resume = "继   续"; // 继续
        public const string MBT_Resume_en = "Continue"; // 继续
        public const string MBT_Resume_ja = "继续"; // 继续

        public const string MBT_SheetAvailable = "未满"; // 未满
        public const string MBT_SheetAvailable_en = "Available"; // 未满
        public const string MBT_SheetAvailable_ja = "未满"; // 未满

        public const string MBT_SheetFull = "满环"; // 满环
        public const string MBT_SheetFull_en = "Full"; // 满环
        public const string MBT_SheetFull_ja = "满环"; // 满环

        public const string MBT_AdjustPos = "调整位置"; // 调整位置
        public const string MBT_AdjustPos_en = "AdjustPos"; // 调整位置
        public const string MBT_AdjustPos_ja = "调整位置"; // 调整位置

        public const string MBT_SelectFile = "选择位置文件"; // 选择位置文件
        public const string MBT_SelectFile_en = "MotionRecipe"; // 选择位置文件
        public const string MBT_SelectFile_ja = "选择位置文件"; // 选择位置文件
    }
}
