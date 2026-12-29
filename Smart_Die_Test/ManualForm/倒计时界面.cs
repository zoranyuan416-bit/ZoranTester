using System;
using System.Threading;
using System.Windows.Forms;
using Smart_Die_Test.Hardware.Composition;

namespace Smart_Die_Test
{
    public partial class 倒计时界面 : Form
    {
        private readonly BatchReturn batch;
        private int totalSeconds;

        private 倒计时界面(BatchReturn batch)
        {
            this.batch = batch;
            InitializeComponent();
        }

        internal static bool RunControlledBatch()
        {
            return RunBatch(batch =>
            {
                using (var window = new 倒计时界面(batch)) window.ShowDialog();
            });
        }

        private static bool RunBatch(Action<BatchReturn> show)
        {
            if (!WorkFlow.TryAcquireManualControlledIo(null, ControlledIoTarget.LowTempThreeNozzleBatch, out var lease, out var reason))
            {
                Warn(reason);
                return false;
            }
            var batch = new BatchReturn(lease);
            bool blowing = false;
            bool displayed = false;
            string displayFailure = null;
            try
            {
                if (!WorkFlow.TryControlledSafeReturn(lease, out var retreat) || retreat.Status != ControlledIoStatus.Confirmed)
                {
                    Warn(retreat.Reason);
                    return false;
                }
                if (!WorkFlow.TryIssueControlledIo(lease, IoAction.Blow, out var start) || start.Status != ControlledIoStatus.Confirmed)
                {
                    Warn(start.Reason);
                    return false;
                }
                blowing = true;
                show(batch);
                displayed = true;
            }
            catch (Exception ex) { displayFailure = ex.Message; }
            finally
            {
                if (blowing) batch.Finish(LowTempBatchExit.WindowClosed); // Covers construction, ShowDialog failure, and unexpected modal exit.
                else if (!lease.Consumed) WorkFlow.TryCancelUnissuedControlledIo(lease);
            }
            if (displayFailure != null) Warn(displayFailure);
            return displayed && batch.Completed;
        }

        private static void Warn(string reason)
        {
            MyMessageBox.Show("低温吸嘴操作未确认，禁止重放，请核对设备与剩余占用。" + reason);
        }

        private sealed class BatchReturn
        {
            private readonly ControlledIoLease lease;
            private int started;
            private int completed;
            internal bool Completed => Volatile.Read(ref completed) != 0;

            internal BatchReturn(ControlledIoLease lease) { this.lease = lease; }

            internal void Finish(LowTempBatchExit exit)
            {
                if (Interlocked.Exchange(ref started, 1) != 0) return;
                try
                {
                    if (!WorkFlow.StopLowTempBatch(lease, exit, out var stop) || stop.Status != ControlledIoStatus.Confirmed)
                    { Warn(stop.Reason); return; }
                    if (!WorkFlow.TryIssueControlledIo(lease, IoAction.Acquire, out var acquire) || acquire.Status != ControlledIoStatus.Confirmed)
                    { Warn(acquire.Reason); return; }
                    if (!WorkFlow.TryReleaseControlledIo(lease))
                    { Warn("真空采样或所有权解除未确认。"); return; }
                    Volatile.Write(ref completed, 1);
                }
                catch (Exception ex) { Warn(ex.Message); }
            }
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            if (MyMessageBox.Show("确认停止控低温吸嘴吹气吗？", "提示", MessageBoxButtons.YesNo) == DialogResult.Yes)
                FinishAndClose(LowTempBatchExit.Stop);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            totalSeconds = Math.Max(0, totalSeconds - 1);
            tb_CountDown.Text = (totalSeconds / 60).ToString("D2") + " : " + (totalSeconds % 60).ToString("D2");
            if (totalSeconds == 0) FinishAndClose(LowTempBatchExit.Expired);
        }

        private void 倒计时界面_Load(object sender, EventArgs e)
        {
            totalSeconds = (int)(GlobalTool.SysIni.PutAutoBlowCountDown * 60);
            timer1.Enabled = true;
        }

        private void FinishAndClose(LowTempBatchExit exit)
        {
            timer1.Stop();
            batch.Finish(exit);
            Close();
        }

        private void 倒计时界面_FormClosed(object sender, FormClosedEventArgs e)
        {
            timer1.Stop();
            batch.Finish(LowTempBatchExit.WindowClosed);
        }
    }
}
