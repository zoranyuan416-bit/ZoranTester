namespace Smart_Die_Test
{
    partial class FrmClearStage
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
            this.btn_LeftStation = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_LeftStation
            // 
            this.btn_LeftStation.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_LeftStation.Location = new System.Drawing.Point(185, 168);
            this.btn_LeftStation.Name = "btn_LeftStation";
            this.btn_LeftStation.Size = new System.Drawing.Size(276, 67);
            this.btn_LeftStation.TabIndex = 1;
            this.btn_LeftStation.Text = "Complete Cleaning";
            this.btn_LeftStation.UseVisualStyleBackColor = true;
            this.btn_LeftStation.Click += new System.EventHandler(this.btn_LeftStation_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(69, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(508, 33);
            this.label1.TabIndex = 2;
            this.label1.Text = "Stage cleaning in progress...";
            // 
            // FrmClearStage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(649, 273);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_LeftStation);
            this.Name = "FrmClearStage";
            this.Text = "Clear Stage";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmClearStage_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_LeftStation;
        private System.Windows.Forms.Label label1;
    }
}