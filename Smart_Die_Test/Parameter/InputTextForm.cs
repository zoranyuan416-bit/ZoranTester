using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class InputTextForm : Form
    {
        /// <summary>
        /// 锁
        /// </summary>
        private static readonly object lockObj = new object();

        /// <summary>
        /// 实例
        /// </summary>
        private static InputTextForm _instance;

        /// <summary>
        /// 实例
        /// </summary>
        public static InputTextForm Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (lockObj)
                    {
                        if (_instance == null)
                        {
                            _instance = new InputTextForm();
                        }
                    }
                }

                return _instance;
            }
        }

        public InputTextForm()
        {
            InitializeComponent();
        }

        public string SN;

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show(this, "Please input 6 or 7 numbers(A-Z or a-z or 0-9) !");
                return;
            }

            if (textBox1.Text.Length != 6 && textBox1.Text.Length != 7)
            {
                MessageBox.Show(this, "Please input 6 or 7 numbers(A-Z or a-z or 0-9) !");
                return;
            }

            // 除字母和数字以外的都是NG
            string strPatten = @"^[A-Za-z0-9]+$";
            if (Regex.IsMatch(textBox1.Text, strPatten) == false)
            {
                MessageBox.Show(this, "Please input 6 or 7 numbers(A-Z or a-z or 0-9) !");
            }

            SN = textBox1.Text;
            DialogResult = DialogResult.OK;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SN = "NG";
            DialogResult = DialogResult.OK;
        }
    }
}
