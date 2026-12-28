
namespace Smart_Die_Test
{
    partial class FrmOSA_Right2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.OSAChart = new Smart_Die_Test.ucChart();
            this.SuspendLayout();
            // 
            // OSAChart
            // 
            this.OSAChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OSAChart.Location = new System.Drawing.Point(0, 0);
            this.OSAChart.Name = "OSAChart";
            this.OSAChart.Size = new System.Drawing.Size(477, 442);
            this.OSAChart.TabIndex = 17;
            // 
            // FrmOSA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(477, 442);
            this.Controls.Add(this.OSAChart);
            this.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "FrmOSA";
            this.Text = "FrmOSA";
            this.Load += new System.EventHandler(this.FrmOSA_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal ucChart OSAChart;
    }
}