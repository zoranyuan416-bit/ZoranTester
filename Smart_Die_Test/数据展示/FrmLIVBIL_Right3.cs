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

namespace Smart_Die_Test
{
    public partial class FrmLIVBIL_Right3: WeifenLuo.WinFormsUI.Docking.DockContent
    {
        public FrmLIVBIL_Right3(string Name)
        {
            InitializeComponent();
            this.Text = Name;
        }
        [DllImport("USER32.dll")]
        public static extern int RemoveMenu(int hMenu, int nPosition, int wFlags);

        [DllImport("USER32.dll")]
        public static extern int GetSystemMenu(int hWnd, int bRevert);

        const int MF_REMOVE = 0x1000;
        const int SC_CLOSE = 0xF060;
        private void FrmLIV_Load(object sender, EventArgs e)
        {
            int hMenu = GetSystemMenu(this.Handle.ToInt32(), 0);
            RemoveMenu(hMenu, SC_CLOSE, MF_REMOVE);
            LIVChart.InitialLIVBILPanel();
        }
    }
}
