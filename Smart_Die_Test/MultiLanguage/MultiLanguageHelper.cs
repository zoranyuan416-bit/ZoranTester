using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace Smart_Die_Test
{
    /// <summary>
    /// 多语言类型
    /// </summary>
    public enum LanguageType
    {
        Chinese = 0,

        English = 1,

        Japanese = 2,
    }

    /// <summary>
    /// 多语言切换
    /// </summary>
    public class MultiLanguageHelper
    {
        /// <summary>
        /// 常规字符串
        /// </summary>
        public const string TextNormal = "TextNormal";

        /// <summary>
        /// 格式化的字符串
        /// </summary>
        public const string TextFormat = "TextFormat";

        /// <summary>
        /// 锁
        /// </summary>
        private static readonly object lockObj = new object();

        /// <summary>
        /// MultiLanguageHelper实例
        /// </summary>
        private static MultiLanguageHelper multiLanguageHelper;

        /// <summary>
        /// MultiLanguageHelper实例
        /// </summary>
        public static MultiLanguageHelper Instance
        {
            get
            {
                if (multiLanguageHelper == null)
                {
                    lock (lockObj)
                    {
                        if (multiLanguageHelper == null)
                        {
                            multiLanguageHelper = new MultiLanguageHelper();
                        }
                    }
                }

                return multiLanguageHelper;
            }
        }

        /// <summary>
        /// 语言类型
        /// </summary>
        private LanguageType _languageType = LanguageType.Chinese;

        public LanguageType LanguageType => _languageType;

        /// <summary>
        /// 设置语言类型
        /// </summary>
        /// <param name="languageType"></param>
        public void SetLanguage(LanguageType languageType)
        {
            _languageType = languageType;
        }

        #region msgs

        /// <summary>
        /// 多语言资源:Dictionary<key1, Dictionary<key2, List<string>{Chinese, English, Japanese}>>
        /// </summary>
        private Dictionary<string, Dictionary<string, List<string>>> _dicLanguage = new Dictionary<string, Dictionary<string, List<string>>>();

        /// <summary>
        /// 读取对应语言的xml文档
        /// </summary>
        /// <param name="frmName"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        public bool ReadXMLText(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    throw new Exception($"Read languange file not exist！");
                }

                _dicLanguage.Clear();
                XmlDocument doc = new XmlDocument();
                doc.Load(path);

                XmlElement root = doc.DocumentElement;
                foreach (XmlNode node1 in root.ChildNodes)
                {
                    string key1 = node1.Attributes["name"].Value;
                    XmlNodeList nodeList1 = node1.SelectNodes("Message");
                    if (nodeList1.Count > 0)
                    {
                        Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();
                        foreach (XmlNode node2 in nodeList1)
                        {
                            List<string> nameList = new List<string>();
                            Array arrayLang = Enum.GetValues(typeof(LanguageType));
                            foreach (var item in arrayLang)
                            {
                                string tempName = string.Empty;
                                XmlNodeList nodeList22 = node2.SelectNodes(item.ToString());
                                if (nodeList22.Count > 0) tempName = nodeList22[0].InnerText;
                                nameList.Add(tempName);
                            }

                            if (nameList.Count > 0)
                            {
                                string key = key1 == TextNormal ? nameList[0] : node2.Attributes["name"].Value;
                                if (!dic.ContainsKey(key)) dic.Add(key, nameList);
                            }
                        }

                        if (!_dicLanguage.ContainsKey(key1)) _dicLanguage.Add(key1, dic);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Read languange file abnormal：{ex.Message}");
            }
        }

        /// <summary>
        /// 中文/英文转为多语言文件
        /// </summary>
        /// <param name="path1">中文路径</param>
        /// <param name="path2">英文路径</param>
        public void ChEn2MultiLanguage(Dictionary<string, Dictionary<string, List<string>>> lang)
        {
            // 写xml
            XmlDocument xmlDoc = new XmlDocument();

            // 添加根节点MultiLanguage
            string rootName = "MultiLanguage";
            XmlElement xmlElement = xmlDoc.CreateElement("", rootName, "");
            xmlDoc.AppendChild(xmlElement);
            XmlNode root = xmlDoc.SelectSingleNode(rootName);

            for (int i = 0; i < lang.Count; i++)
            {
                string keyForm = lang.Keys.ToList()[i];
                XmlElement xeControls = xmlDoc.CreateElement("Messages");
                xeControls.SetAttribute("name", keyForm);
                root.AppendChild(xeControls);

                for (int j = 0; j < lang[keyForm].Count; j++)
                {
                    string keyControl = lang[keyForm].Keys.ToList()[j];
                    XmlElement xeControl = xmlDoc.CreateElement("Message");
                    xeControl.SetAttribute("name", keyControl);
                    xeControls.AppendChild(xeControl);

                    // 中文
                    XmlElement xeChinese = xmlDoc.CreateElement("Chinese");
                    xeChinese.InnerText = lang[keyForm][keyControl][0];
                    xeControl.AppendChild(xeChinese);

                    // 英文
                    XmlElement xeEnglish = xmlDoc.CreateElement("English");
                    xeEnglish.InnerText = lang[keyForm][keyControl][1];
                    xeControl.AppendChild(xeEnglish);

                    // 日文
                    XmlElement xeJapanese = xmlDoc.CreateElement("Japanese");
                    xeJapanese.InnerText = " ";
                    xeControl.AppendChild(xeJapanese);
                }
            }

            // 保存
            xmlDoc.Save("D:\\MultiLanguage.xml");
        }

        /// <summary>
        /// 根据key获取对应语言类型的信息
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetMsg(string key2, bool isNormal = true)
        {
            string msg = string.Empty;
            string key1 = TextNormal;
            if (!isNormal)
            {
                key1 = TextFormat;
                if (_dicLanguage.ContainsKey(key1) && _dicLanguage[key1].ContainsKey(key2))
                {
                    List<string> msgList = _dicLanguage[key1][key2];
                    if (msgList.Count > (int)_languageType) msg = msgList[(int)_languageType];
                }

                return string.IsNullOrWhiteSpace(msg) ? key2 : msg;
            }

            // TextNormal 模式
            msg = key2;
            if (_dicLanguage.ContainsKey(key1) && _dicLanguage[key1].ContainsKey(key2))
            {
                List<string> msgList = _dicLanguage[key1][key2];
                if (msgList.Count > (int)_languageType) msg = msgList[(int)_languageType];
            }

            return string.IsNullOrWhiteSpace(msg) ? key2 : msg;
        }

        /// <summary>
        /// 根据key获取对应语言类型的信息
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetMsgLog(string key2, bool isNormal = true)
        {
            string msg = string.Empty;
            string key1 = TextNormal;
            if (!isNormal)
            {
                key1 = TextFormat;
                if (_dicLanguage[key1].ContainsKey(key2))
                {
                    List<string> msgList = _dicLanguage[key1][key2];
                    if (msgList.Count > (int)_languageType) msg = _languageType == LanguageType.Chinese ? msgList[(int)_languageType] : ($"{msgList[(int)_languageType]}(Chinese: {msgList[0]})");
                }

                return string.IsNullOrWhiteSpace(msg) ? key2 : msg;
            }

            // TextNormal 模式
            msg = key2;
            if (_dicLanguage[key1].ContainsKey(key2))
            {
                List<string> msgList = _dicLanguage[key1][key2];
                if (msgList.Count > (int)_languageType) msg = _languageType == LanguageType.Chinese ? msgList[(int)_languageType] : ($"{msgList[(int)_languageType]}(Chinese: {msgList[0]})");
            }

            return string.IsNullOrWhiteSpace(msg) ? key2 : msg;
        }

        #endregion

        #region msg

        /// <summary>
        /// 读取对应语言的xml文档
        /// </summary>
        /// <param name="frmName"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        public Dictionary<string, List<string>> ReadXMLTextTemp(string path)
        {
            Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();

            try
            {
                if (!File.Exists(path))
                {
                    throw new Exception($"Read languange file not exist！");
                }

                XmlDocument doc = new XmlDocument();
                doc.Load(path);

                XmlElement root = doc.DocumentElement;
                string nodeName = string.Empty;
                if (root.ChildNodes.Count > 0)
                {
                    foreach (XmlNode node2 in root.ChildNodes)
                    {
                        List<string> nameList = new List<string>();
                        Array arrayLang = Enum.GetValues(typeof(LanguageType));
                        foreach (var item in arrayLang)
                        {
                            string tempName = string.Empty;
                            XmlNodeList nodeList22 = node2.SelectNodes(item.ToString());
                            if (nodeList22.Count > 0) tempName = nodeList22[0].InnerText;
                            nameList.Add(tempName);
                        }

                        if (nameList.Count > 0)
                        {
                            string key = node2.Attributes["name"].Value;
                            if (!dic.ContainsKey(key)) dic.Add(key, nameList);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception($"Read languange file abnormal：{ex.Message}");
            }

            return dic;
        }

        /*
        /// <summary>
        /// 多语言资源<MsgName, List<string>{Chinese, English, Japanese}>
        /// </summary>
        private Dictionary<string, List<string>> _dicLanguage2 = new Dictionary<string, List<string>>();

        /// <summary>
        /// 读取对应语言的xml文档
        /// </summary>
        /// <param name="frmName"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        public bool ReadXMLText(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    throw new Exception($"读取多语言文件时路径不存在！");
                }

                _dicLanguage.Clear();
                XmlDocument doc = new XmlDocument();
                doc.Load(path);

                XmlElement root = doc.DocumentElement;
                string nodeName = string.Empty;
                if (root.ChildNodes.Count > 0)
                {
                    foreach (XmlNode node2 in root.ChildNodes)
                    {
                        List<string> nameList = new List<string>();
                        Array arrayLang = Enum.GetValues(typeof(LanguageType));
                        foreach (var item in arrayLang)
                        {
                            string tempName = string.Empty;
                            XmlNodeList nodeList22 = node2.SelectNodes(item.ToString());
                            if (nodeList22.Count > 0) tempName = nodeList22[0].InnerText;
                            nameList.Add(tempName);
                        }

                        if (nameList.Count > 0)
                        {
                            string key = nameList[0]; // node2.Attributes["name"].Value;
                        if (!_dicLanguage.ContainsKey(key)) _dicLanguage.Add(key, nameList);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"读取多语言文件异常：{ex.Message}");
            }
        }

        /// <summary>
        /// 中文文转为多语言文件
        /// </summary>
        public void Ch2MultiLanguage(Dictionary<string, string> chLang)
        {
            // 写xml
            XmlDocument xmlDoc = new XmlDocument();

            // 添加根节点MultiLanguage
            string rootName = "MultiLanguage";
            XmlElement xeControls = xmlDoc.CreateElement("", rootName, "");
            xmlDoc.AppendChild(xeControls);
            xmlDoc.SelectSingleNode(rootName);

            var keyList = chLang.Keys.ToList();
            for (int j = 0; j < chLang.Count; j++)
            {
                string keyControl = keyList[j];
                XmlElement xeControl = xmlDoc.CreateElement("Message");
                xeControl.SetAttribute("name", keyControl);
                xeControls.AppendChild(xeControl);

                // 中文
                XmlElement xeChinese = xmlDoc.CreateElement(nameof(LanguageType.Chinese));
                xeChinese.InnerText = chLang[keyControl];
                xeControl.AppendChild(xeChinese);

                // 英文
                XmlElement xeEnglish = xmlDoc.CreateElement(nameof(LanguageType.English));
                xeEnglish.InnerText = " "; // enLang[keyForm][keyControl];
                xeControl.AppendChild(xeEnglish);

                // 日文
                XmlElement xeJapanese = xmlDoc.CreateElement(nameof(LanguageType.Japanese));
                xeJapanese.InnerText = " ";
                xeControl.AppendChild(xeJapanese);
            }

            // 保存
            xmlDoc.Save($"D:\\{rootName}.xml");
        }

        /// <summary>
        /// 根据key获取对应语言类型的信息
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetMsg(string key)
        {
            string msg = string.Empty;
            if (_dicLanguage.ContainsKey(key))
            {
                List<string> msgList = _dicLanguage[key];
                if (msgList.Count > (int)_languageType) msg = msgList[(int)_languageType];
            }

            return msg;
        }

        /// <summary>
        /// 根据key获取对应语言类型的信息
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetMsgLog(string key)
        {
            string msg = string.Empty;
            if (_dicLanguage.ContainsKey(key))
            {
                List<string> msgList = _dicLanguage[key];
                if (msgList.Count > (int)_languageType)
                {
                    msg = _languageType == LanguageType.Chinese ? msgList[(int)_languageType] : ($"{msgList[(int)_languageType]}(Chinese: {msgList[0]})");
                }
            }

            return msg;
        }
        */

        #endregion
    }
}
