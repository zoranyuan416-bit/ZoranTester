using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IStelightSMU
{
    public partial class FrmSMUConfiguration : Form
    {
        ISMU SMUDevice;
        public FrmSMUConfiguration(ISMU smu)
        {
            InitializeComponent();
            SMUDevice = smu;
        }

        private void contextMenuStrip1_Click(object sender, EventArgs e)
        {
           
          
        }
        private SMUConfigCollection smuconfig = new SMUConfigCollection();
        private void button1_Click(object sender, EventArgs e)
        {
            if (smuconfig.SMU == null)
                smuconfig.SMU = new List<SingleSMUNConfig>();
            smuconfig.SMU.Clear();
            for (int i = 0; i < dataGridView1.RowCount; i++)
            {
                SingleSMUNConfig singleSMUNConfig = new SingleSMUNConfig();
                singleSMUNConfig.DeviceName = dataGridView1.Rows[i].Cells[0].Value==null?"": dataGridView1.Rows[i].Cells[0].Value.ToString();
                singleSMUNConfig.Channel = dataGridView1.Rows[i].Cells[1].Value == null ? "" : dataGridView1.Rows[i].Cells[1].Value.ToString();
                singleSMUNConfig.IpString = dataGridView1.Rows[i].Cells[2].Value == null ? "" : dataGridView1.Rows[i].Cells[2].Value.ToString();
                singleSMUNConfig.SYNCMode= dataGridView1.Rows[i].Cells[3].Value == null ? "" : dataGridView1.Rows[i].Cells[3].Value.ToString();
                singleSMUNConfig.TriggerIOChannel= dataGridView1.Rows[i].Cells[4].Value == null ? "" : dataGridView1.Rows[i].Cells[4].Value.ToString();
                singleSMUNConfig.InterSYNCMode = dataGridView1.Rows[i].Cells[5].Value == null ? "" : dataGridView1.Rows[i].Cells[5].Value.ToString();
                smuconfig.SMU.Add(singleSMUNConfig);
            }
            smuconfig.SMUSweepTimes = (int)numericUpDown1.Value;
            try
            {
                STE.Common.XML.XMLHelper.Serializer(SMUDevice.SmuConfigPath + "\\SMUConfig.xml", smuconfig, smuconfig.GetType());
                MessageBox.Show("Success");
              //  this.Close();
            }
            catch (Exception ex)
            {
                STE.Common.XML.XMLHelper.Serializer(@"C:\LIV\Config" + "\\SMUConfig.xml", smuconfig, smuconfig.GetType());
            }
        }

        private void FrmSMUConfiguration_Load(object sender, EventArgs e)
        {
            smuconfig = (SMUConfigCollection)STE.Common.XML.XMLHelper.Deserializer(SMUDevice.SmuConfigPath + "\\SMUConfig.xml", smuconfig.GetType());
            for (int i = 0; i < smuconfig.SMU.Count; i++)
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells[0].Value= smuconfig.SMU[i].DeviceName ;
                dataGridView1.Rows[i].Cells[1].Value = smuconfig.SMU[i].Channel;
                dataGridView1.Rows[i].Cells[2].Value=  smuconfig.SMU[i].IpString;


                dataGridView1.Rows[i].Cells[3].Value = smuconfig.SMU[i].SYNCMode ;
                dataGridView1.Rows[i].Cells[4].Value = smuconfig.SMU[i].TriggerIOChannel ;
                dataGridView1.Rows[i].Cells[5].Value = smuconfig.SMU[i].InterSYNCMode ;
            }
            numericUpDown1.Value =(decimal) smuconfig.SMUSweepTimes;
        }

        private void contextMenuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
          
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
        }
    }
}
