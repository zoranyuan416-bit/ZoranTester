
namespace Smart_Die_Test
{
    partial class FrmLIVBIL_Right4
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
            this.LIVChart = new Smart_Die_Test.ucChart();
            this.SuspendLayout();
            // 
            // LIVChart
            // 
            this.LIVChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LIVChart.Location = new System.Drawing.Point(0, 0);
            this.LIVChart.Name = "LIVChart";
            this.LIVChart.Size = new System.Drawing.Size(448, 395);
            this.LIVChart.TabIndex = 15;
            // 
            // FrmLIV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(448, 395);
            this.Controls.Add(this.LIVChart);
            this.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "FrmLIV";
            this.Text = "FrmLIV";
            this.Load += new System.EventHandler(this.FrmLIV_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal ucChart LIVChart;
    }
}