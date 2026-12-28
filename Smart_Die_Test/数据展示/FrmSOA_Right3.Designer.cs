
namespace Smart_Die_Test
{
    partial class FrmSOA_Right3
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
            this.SOAChart = new Smart_Die_Test.ucChart();
            this.SuspendLayout();
            // 
            // SOAChart
            // 
            this.SOAChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SOAChart.Location = new System.Drawing.Point(0, 0);
            this.SOAChart.Name = "SOAChart";
            this.SOAChart.Size = new System.Drawing.Size(800, 450);
            this.SOAChart.TabIndex = 19;
            // 
            // FrmSOA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.SOAChart);
            this.Name = "FrmSOA";
            this.Text = "FrmSOA";
            this.Load += new System.EventHandler(this.FrmSOA_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal ucChart SOAChart;
    }
}