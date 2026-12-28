using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public class MyMessageBox
    {
        private const string _caption_en = "Tips:";
        private const string _caption_zh = "提示：";
        private static string Caption => MultiLanguageHelper.Instance.LanguageType == LanguageType.Chinese ? _caption_zh : _caption_en;

        private static string GetLanguage(string msg)
        {
            return MultiLanguageHelper.Instance.GetMsg(msg);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, bool displayHelpButton)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon, defaultButton, options, displayHelpButton);
        }

        public static DialogResult Show(string text)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text);
        }

        public static DialogResult Show(string text, string caption)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon, defaultButton);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator, object param)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon, defaultButton, options, helpFilePath, navigator, param);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, HelpNavigator navigator)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon, defaultButton, options, helpFilePath, navigator);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath, string keyword)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon, defaultButton, options, helpFilePath, keyword);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options, string helpFilePath)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon, defaultButton, options, helpFilePath);
        }

        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton, MessageBoxOptions options)
        {
            text = GetLanguage(text);
            return MessageBox.Show(text, Caption, buttons, icon, defaultButton, options);
        }

    }
}
