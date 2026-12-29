using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Smart_Die_Test.Hardware.Composition;

namespace Smart_Die_Test
{
    public partial class FrmIO : Form
    {
        // Closing/reopening the diagnostic window must not discard an active idle IO owner.
        private static ControlledIoLease diagnosticLease;
        public FrmIO()
        {
            InitializeComponent();
            var nozzleActions = new ContextMenuStrip(components);
            nozzleActions.Items.Add("Nozzle: acquire vacuum", null, (sender, e) => IssueNozzleTransition(VacuumTransition.Acquire));
            nozzleActions.Items.Add("Nozzle: blow", null, (sender, e) => IssueNozzleTransition(VacuumTransition.Blow));
            nozzleActions.Items.Add("Nozzle: stop blowing", null, (sender, e) => IssueNozzleTransition(VacuumTransition.StopBlow));
            nozzleActions.Items.Add("Nozzle: close vacuum and air", null, (sender, e) => IssueNozzleTransition(VacuumTransition.Release));
            nozzleActions.Items.Add("Nozzle: retreat Z only", null, (sender, e) => IssueNozzleTransition(null));
            dgv_doList.ContextMenuStrip = nozzleActions;
            dgv_doList.CellMouseDown += (sender, e) =>
            {
                if (e.Button != MouseButtons.Right) return;
                dgv_doList.ClearSelection();
                if (e.RowIndex >= 0) dgv_doList.Rows[e.RowIndex].Selected = true;
            };
        }
        /// <summary>
        /// 窗体对象实例
        /// </summary>
        private static FrmIO _instance;
        public static FrmIO Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                    _instance = new FrmIO();
                return _instance;
            }
        }
        private void dgv_doList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // A grid click has only a diagnostic address. Never infer an output action or toggle from it.
        }

        private void IssueNozzleTransition(VacuumTransition? transition)
        {
            if (dgv_doList.SelectedRows.Count != 1) return;
            var cells = dgv_doList.SelectedRows[0].Cells;
            if (!(cells[0].Value is int card) || !(cells[1].Value is int output) || !(cells[2].Value is int node) ||
                !(cells[3].Value is OutPutNameType logical)) return;
            var lease = diagnosticLease;
            VacuumTarget target;
            if (lease == null)
            {
                if (!WorkFlow.TryAcquireControlledDiagnosticIo(logical, card, output, node, out lease, out target, out var reason))
                {
                    MessageBox.Show(this, reason);
                    return;
                }
                diagnosticLease = lease;
            }
            else if (!WorkFlow.TryMatchControlledDiagnosticIo(lease, logical, card, output, node, out target))
            {
                MessageBox.Show(this, "Finish the already owned nozzle before selecting a different output");
                return;
            }

            string failure = null;
            bool issued = transition.HasValue
                ? TryIssueNozzleTransition(lease, target, transition.Value, out failure)
                : TryRetreatNozzle(lease, out failure);
            if (!issued)
            {
                if (!lease.Consumed && (WorkFlow.TryCancelUnissuedControlledIo(lease) || lease.Owner.StopRequested))
                    diagnosticLease = null;
                MessageBox.Show(this, failure);
                return;
            }
            if (lease.State != ControlledNozzleState.Vacuum) return; // Keep the original empty proof through StopBlow and recovery.
            if (WorkFlow.TryReleaseControlledIo(lease)) diagnosticLease = null;
            else
                MessageBox.Show(this, "The output was confirmed but ownership could not be released");
        }

        private static bool TryIssueNozzleTransition(ControlledIoLease lease, VacuumTarget target, VacuumTransition transition, out string reason)
        {
            bool success = WorkFlow.TryIssueControlledVacuum(lease, target, transition, out var result);
            reason = result.Reason;
            return success;
        }

        private static bool TryRetreatNozzle(ControlledIoLease lease, out string reason)
        {
            bool success = WorkFlow.TryControlledSafeReturn(lease, out var result);
            reason = result.Reason;
            return success;
        }

        private void FrmIO_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < GlobalTool.EquipSetting.InPutList.Count; i++)
            {
                dgv_diList.Rows.Add();
                dgv_diList.Rows[FrmIO.Instance.dgv_diList.RowCount - 1].Cells[0].Value = GlobalTool.EquipSetting.InPutList[i].CardNo;
                dgv_diList.Rows[FrmIO.Instance.dgv_diList.RowCount - 1].Cells[1].Value = GlobalTool.EquipSetting.InPutList[i].InPutNo;
                dgv_diList.Rows[FrmIO.Instance.dgv_diList.RowCount - 1].Cells[2].Value = GlobalTool.EquipSetting.InPutList[i].CanNode;

                dgv_diList.Rows[FrmIO.Instance.dgv_diList.RowCount - 1].Cells[3].Value = GlobalTool.EquipSetting.InPutList[i].DiName;
                dgv_diList.Rows[FrmIO.Instance.dgv_diList.RowCount - 1].Cells[4].Value = MultiLanguageHelper.Instance.LanguageType == LanguageType.English ? GlobalTool.EquipSetting.InPutList[i].EnDiDec : GlobalTool.EquipSetting.InPutList[i].DiDec;
                dgv_diList.Rows[FrmIO.Instance.dgv_diList.RowCount - 1].Cells[5].Value = imageList1.Images[0];
            }
            for (int i = 0; i < GlobalTool.EquipSetting.OutPutList.Count; i++)
            {
                dgv_doList.Rows.Add();
                dgv_doList.Rows[FrmIO.Instance.dgv_doList.RowCount - 1].Cells[0].Value = GlobalTool.EquipSetting.OutPutList[i].CardNo;
                dgv_doList.Rows[FrmIO.Instance.dgv_doList.RowCount - 1].Cells[1].Value = GlobalTool.EquipSetting.OutPutList[i].OutPutNo;
                dgv_doList.Rows[FrmIO.Instance.dgv_doList.RowCount - 1].Cells[2].Value = GlobalTool.EquipSetting.OutPutList[i].CanNode;

                dgv_doList.Rows[FrmIO.Instance.dgv_doList.RowCount - 1].Cells[3].Value = GlobalTool.EquipSetting.OutPutList[i].DoName;
                dgv_doList.Rows[FrmIO.Instance.dgv_doList.RowCount - 1].Cells[4].Value = MultiLanguageHelper.Instance.LanguageType == LanguageType.English ? GlobalTool.EquipSetting.OutPutList[i].EnDec: GlobalTool.EquipSetting.OutPutList[i].DoDec;
                dgv_doList.Rows[FrmIO.Instance.dgv_doList.RowCount - 1].Cells[6].Value = imageList1.Images[0];
            }
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            IORefresh();
            timer1.Start();
        }
        public void IORefresh()
        {
            if (GlobalTool.AxisContorl == null) return;
            for (int i = 0; i < dgv_diList.RowCount; i++)
            {
                ushort cardNo = (ushort)Convert.ToInt16(dgv_diList.Rows[i].Cells[0].Value);
                ushort inNo = (ushort)Convert.ToInt16(dgv_diList.Rows[i].Cells[1].Value);
                int canNo = Convert.ToInt16(dgv_diList.Rows[i].Cells[2].Value);
                bool Status=false;
                if (canNo>0)
                {
                    ushort res = 0;
                    CanIO.nmc_read_inbit(cardNo, (ushort)canNo, inNo, ref res);
                    if (res==0)
                    {
                        dgv_diList.Rows[i].Cells[5].Value = imageList1.Images[1];
                    }
                    else
                    {
                        dgv_diList.Rows[i].Cells[5].Value = imageList1.Images[0];
                    }
                }
                else
                {
                    if (inNo>15)
                    {
                        short res = CanIO.dmc_read_inbit_append(cardNo, inNo);
                        if (res == 1)
                        {
                            dgv_diList.Rows[i].Cells[5].Value = imageList1.Images[1];
                        }
                        else
                        {
                            dgv_diList.Rows[i].Cells[5].Value = imageList1.Images[0];
                        }
                    }
                    else
                    {
                        GlobalTool.AxisContorl.GetIOValue(Convert.ToInt16(dgv_diList.Rows[i].Cells[0].Value), Convert.ToInt16(dgv_diList.Rows[i].Cells[1].Value), ref Status);
                        dgv_diList.Rows[i].Cells[5].Value = Status ? imageList1.Images[1] : imageList1.Images[0];
                    }

                }

            }
            for (int i = 0; i < dgv_doList.RowCount; i++)
            {
                bool Status = false;
                ushort cardNo = (ushort)Convert.ToInt16(dgv_doList.Rows[i].Cells[0].Value);
                ushort outNo = (ushort)Convert.ToInt16(dgv_doList.Rows[i].Cells[1].Value);
                int canNo = Convert.ToInt16(dgv_doList.Rows[i].Cells[2].Value);
  
                if (canNo > 0)
                {
                    ushort res = 0;
                    CanIO.nmc_read_outbit(cardNo, (ushort)canNo, outNo, ref res);

                    if (res==0)
                    {
                        dgv_doList.Rows[i].Cells[6].Value = imageList1.Images[1];
                    }
                    else
                    {
                        dgv_doList.Rows[i].Cells[6].Value = imageList1.Images[0];
                    }
                }
                else if (outNo > 15)
                {
                    short res=CanIO.dmc_read_outbit_append(cardNo, outNo);

                    if (res == 0)
                    {
                        dgv_doList.Rows[i].Cells[6].Value = imageList1.Images[1];
                    }
                    else
                    {
                        dgv_doList.Rows[i].Cells[6].Value = imageList1.Images[0];
                    }
                }
                else
                {
                    dgv_doList.Rows[i].Cells[6].Value = GlobalTool.AxisContorl.GetOutStatusValue(Convert.ToInt16(dgv_doList.Rows[i].Cells[0].Value), Convert.ToInt16(dgv_doList.Rows[i].Cells[1].Value)) ? imageList1.Images[1] : imageList1.Images[0];
                }
            }
        }
    }
}
