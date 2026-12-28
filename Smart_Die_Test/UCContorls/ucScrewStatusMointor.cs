using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    public partial class ucScrewStatusMointor : UserControl
    {
        public ucScrewStatusMointor()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 1 上料  2 下料
        /// </summary>
        public int SrcrewIndex { set; get; }
        private void RefreshIO(PictureBox pbx, InPutNameType inputio)
        {
            if(pbx.IsHandleCreated)
                pbx.Invoke(new Action(() => { pbx.Image = GlobalTool.ReadInPutStatus(inputio) ? imageList2.Images[1] : imageList2.Images[0]; }));
        }
        private void RefreshOutIO(PictureBox pbx, OutPutNameType outputio)
        {
            if (this.IsHandleCreated)
            {
                pbx.Invoke(new Action(() => { pbx.Image = GlobalTool.ReadOutPutStatus(outputio) ? imageList2.Images[1] : imageList2.Images[0]; }));
            }
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                RefreshIO(pictureBox1, SrcrewIndex==1? InPutNameType.上料锁螺丝气缸上位: InPutNameType.下料锁螺丝气缸上位);
                RefreshIO(pictureBox2, SrcrewIndex == 1 ? InPutNameType.上料锁螺丝气缸下位:InPutNameType.下料锁螺丝气缸下位);

                RefreshIO(pictureBox3, SrcrewIndex == 1  ? InPutNameType.上料锁螺丝右电机1BUSY:InPutNameType.下料锁螺丝右电机3BUSY);
                RefreshIO(pictureBox4, SrcrewIndex == 1 ? InPutNameType.上料锁螺丝右电机1OK:InPutNameType.下料锁螺丝右电机3OK);
                RefreshIO(pictureBox5, SrcrewIndex == 1 ? InPutNameType.上料锁螺丝右电机1Error:InPutNameType.下料锁螺丝右电机3Error);
                RefreshIO(pictureBox8, SrcrewIndex == 1 ? InPutNameType.上料锁螺丝左电机2BUSY : InPutNameType.下料锁螺丝左电机4BUSY);
                RefreshIO(pictureBox7, SrcrewIndex == 1 ? InPutNameType.上料锁螺丝左电机2OK : InPutNameType.下料锁螺丝左电机4OK);
                RefreshIO(pictureBox6, SrcrewIndex == 1 ? InPutNameType.上料锁螺丝左电机2Error:InPutNameType.下料锁螺丝左电机4Error);


                RefreshOutIO(pictureBox9, SrcrewIndex == 1 ? OutPutNameType.上料锁螺丝右电机1刹车 : OutPutNameType.下料锁螺丝右电机3刹车);
                RefreshOutIO(pictureBox10, SrcrewIndex == 1 ? OutPutNameType.上料锁螺丝左电机2刹车 : OutPutNameType.下料锁螺丝左电机4刹车);


                RefreshOutIO(pictureBox22, SrcrewIndex == 1 ? OutPutNameType.上料锁螺丝气缸电磁阀1:OutPutNameType.下料锁螺丝气缸电磁阀1);
                RefreshOutIO(pictureBox21, SrcrewIndex == 1 ? OutPutNameType.上料锁螺丝气缸电磁阀2 : OutPutNameType.下料锁螺丝气缸电磁阀2);
            }
            catch
            { }
        }

        private void ucScrewStatusMointor_Load(object sender, EventArgs e)
        {
            foreach (var item in this.Controls)
            {
                if (item is PictureBox)
                {
                    ((PictureBox)item).Image = imageList2.Images[1];
                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }
    }
}
