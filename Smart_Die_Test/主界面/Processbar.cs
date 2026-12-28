using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test.主界面
{
    public partial class Processbar : Form
    {
        public Processbar()
        {
            InitializeComponent();
        
        }
        private static Processbar _instance;
        public static Processbar Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new Processbar();
                return _instance;
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {
           
        }
    }
}
