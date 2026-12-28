using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class RDFrmDataShow : BaseFrom
    {
        public RDFrmDataShow()
        {
            InitializeComponent();
        }
        private static RDFrmDataShow _instance;
        public static RDFrmDataShow Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new RDFrmDataShow();
                return _instance;
            }
        }
        protected override void OnShown(EventArgs e)
        {
            Screen[] sc = Screen.AllScreens;
            if (sc.Count() == 2)
            {
                for (int i = 0; i < Screen.AllScreens.Length; i++)
                {
                    if (sc[i].Primary == false)
                    {
                        //this.Left = sc[i].Bounds.Left + i!=0?((sc[i-1].Bounds.Width - this.Width) / 2):0;
                        //this.Top = (sc[i].Bounds.Height - this.Height) / 2;
                    }
                }
                //我的显示器sc[0]是第二块屏幕，
            }
            base.OnShown(e);
        }
        private void FrmDataShow_Load(object sender, EventArgs e)
        {
            this.Text = "Version:" + Application.ProductVersion;
            lbDevice.Text = STD_IFrameWork.cFrameWork.cFrameWorkParameter.RigNo;
            //this.dataGridView1.CellMouseDoubleClick += dataGridView1_MouseDoubleClick;
            //this.dataGridView4.CellMouseDoubleClick += dataGridView1_MouseDoubleClick;
            //this.dataGridView5.CellMouseDoubleClick += dataGridView1_MouseDoubleClick;

            //this.dataGridView7.CellMouseDoubleClick += dataGridView1_MouseDoubleClick;
            //this.dataGridView8.CellMouseDoubleClick += dataGridView1_MouseDoubleClick;
            //this.dataGridView9.CellMouseDoubleClick += dataGridView1_MouseDoubleClick;

            DataGridView_RightSumaaryResult = dataGridView5;

        }


        public static DataGridView DataGridView_LeftSumaaryResult = null;
        public static DataGridView DataGridView_RightSumaaryResult = null;


        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void RightOSAChart_Load(object sender, EventArgs e)
        {

        }

 
        private void splitContainer4_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }
    }
}
