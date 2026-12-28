using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Die_Test
{
    [Serializable]
  public  class FrmSelizeConfig
    {
        public string ControlName { set; get; }
        public int FrmHight { set; get; }
        public int FrmWidth { set; get; }
        public int FrmLocationX { set; get; }
        public int FrmLocationY { set; get; }
        public FormWindowState IsMinBox { set; get; }
    }
    public class LstFrmSerializConfig
    {
        private List<FrmSelizeConfig> _LstCofig = new List<FrmSelizeConfig>();
        public List<FrmSelizeConfig> LstCofig
        {
            set { _LstCofig = value; }
            get { return _LstCofig; }
        }
    }
}
