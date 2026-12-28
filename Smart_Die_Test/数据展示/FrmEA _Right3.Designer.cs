
namespace Smart_Die_Test
{
    partial class FrmEA_Right3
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
            this.EAChart = new Smart_Die_Test.ucChart();
            this.SuspendLayout();
            // 
            // EAChart
            // 
            this.EAChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EAChart.Location = new System.Drawing.Point(0, 0);
            this.EAChart.Margin = new System.Windows.Forms.Padding(4);
            this.EAChart.Name = "EAChart";
            this.EAChart.Size = new System.Drawing.Size(583, 518);
            this.EAChart.TabIndex = 19;
            // 
            // FrmEA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(583, 518);
            this.Controls.Add(this.EAChart);
            this.Name = "FrmEA";
            this.Text = "FrmEA";
            this.Load += new System.EventHandler(this.FrmEA_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal ucChart EAChart;
    }
}