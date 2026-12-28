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
    public partial class FrmMsg : WeifenLuo.WinFormsUI.Docking.DockContent
    {
        public FrmMsg()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 窗体对象实例
        /// </summary>
        private static FrmMsg _instance;
        public static FrmMsg Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new FrmMsg();
                return _instance;
            }
        }
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);

        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        private void FrmMsg_Load(object sender, EventArgs e)
        {
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
            this.CloseButton = false;
        }
    }
}
