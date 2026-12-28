using System.Windows.Forms;

namespace Smart_Die_Test.AlgorithmOfflineTool
{
    partial class FrmOfflineCal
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
            this.btn_CalR = new System.Windows.Forms.Button();
            this.btn_CalL = new System.Windows.Forms.Button();
            this.cbx_LIV = new System.Windows.Forms.CheckBox();
            this.cbx_OSA = new System.Windows.Forms.CheckBox();
            this.cbx_FFP = new System.Windows.Forms.CheckBox();
            this.customGroupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv_R_LIV = new System.Windows.Forms.DataGridView();
            this.dgv_Path = new System.Windows.Forms.DataGridView();
            this.tb_SummaryName = new System.Windows.Forms.TextBox();
            this.lb_SummaryName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tb_PowerGain = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.customGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_R_LIV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Path)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_CalR
            // 
            this.btn_CalR.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_CalR.Location = new System.Drawing.Point(41, 72);
            this.btn_CalR.Name = "btn_CalR";
            this.btn_CalR.Size = new System.Drawing.Size(169, 41);
            this.btn_CalR.TabIndex = 0;
            this.btn_CalR.Text = "Excute Right Cal";
            this.btn_CalR.UseVisualStyleBackColor = true;
            this.btn_CalR.Click += new System.EventHandler(this.btn_CalR_Click);
            // 
            // btn_CalL
            // 
            this.btn_CalL.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_CalL.Location = new System.Drawing.Point(970, 72);
            this.btn_CalL.Name = "btn_CalL";
            this.btn_CalL.Size = new System.Drawing.Size(124, 41);
            this.btn_CalL.TabIndex = 1;
            this.btn_CalL.Text = "Excute Left Cal";
            this.btn_CalL.UseVisualStyleBackColor = true;
            this.btn_CalL.Click += new System.EventHandler(this.btn_CalL_Click);
            // 
            // cbx_LIV
            // 
            this.cbx_LIV.AutoSize = true;
            this.cbx_LIV.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_LIV.Location = new System.Drawing.Point(44, 36);
            this.cbx_LIV.Name = "cbx_LIV";
            this.cbx_LIV.Size = new System.Drawing.Size(47, 18);
            this.cbx_LIV.TabIndex = 2;
            this.cbx_LIV.Text = "LIV";
            this.cbx_LIV.UseVisualStyleBackColor = true;
            this.cbx_LIV.Click += new System.EventHandler(this.cbx_LIV_Click);
            // 
            // cbx_OSA
            // 
            this.cbx_OSA.AutoSize = true;
            this.cbx_OSA.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_OSA.Location = new System.Drawing.Point(105, 36);
            this.cbx_OSA.Name = "cbx_OSA";
            this.cbx_OSA.Size = new System.Drawing.Size(47, 18);
            this.cbx_OSA.TabIndex = 3;
            this.cbx_OSA.Text = "OSA";
            this.cbx_OSA.UseVisualStyleBackColor = true;
            this.cbx_OSA.Click += new System.EventHandler(this.cbx_OSA_Click);
            // 
            // cbx_FFP
            // 
            this.cbx_FFP.AutoSize = true;
            this.cbx_FFP.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_FFP.Location = new System.Drawing.Point(166, 36);
            this.cbx_FFP.Name = "cbx_FFP";
            this.cbx_FFP.Size = new System.Drawing.Size(47, 18);
            this.cbx_FFP.TabIndex = 4;
            this.cbx_FFP.Text = "FFP";
            this.cbx_FFP.UseVisualStyleBackColor = true;
            this.cbx_FFP.Click += new System.EventHandler(this.cbx_FFP_Click);
            // 
            // customGroupBox1
            // 
            this.customGroupBox1.Controls.Add(this.dataGridView1);
            this.customGroupBox1.Location = new System.Drawing.Point(237, 119);
            this.customGroupBox1.Name = "customGroupBox1";
            this.customGroupBox1.Size = new System.Drawing.Size(709, 587);
            this.customGroupBox1.TabIndex = 5;
            this.customGroupBox1.TabStop = false;
            this.customGroupBox1.Text = "Result";
            // 
            // dgv_R_LIV
            // 
            this.dgv_R_LIV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_R_LIV.Location = new System.Drawing.Point(6, 39);
            this.dgv_R_LIV.Name = "dgv_R_LIV";
            this.dgv_R_LIV.RowTemplate.Height = 23;
            this.dgv_R_LIV.Size = new System.Drawing.Size(697, 548);
            this.dgv_R_LIV.TabIndex = 0;
            // 
            // dgv_Path
            // 
            this.dgv_Path.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Path.Location = new System.Drawing.Point(237, 12);
            this.dgv_Path.Name = "dgv_Path";
            this.dgv_Path.RowTemplate.Height = 23;
            this.dgv_Path.Size = new System.Drawing.Size(709, 101);
            this.dgv_Path.TabIndex = 12;
            // 
            // tb_SummaryName
            // 
            this.tb_SummaryName.Location = new System.Drawing.Point(113, 132);
            this.tb_SummaryName.Name = "tb_SummaryName";
            this.tb_SummaryName.Size = new System.Drawing.Size(100, 21);
            this.tb_SummaryName.TabIndex = 13;
            // 
            // lb_SummaryName
            // 
            this.lb_SummaryName.AutoSize = true;
            this.lb_SummaryName.Location = new System.Drawing.Point(30, 135);
            this.lb_SummaryName.Name = "lb_SummaryName";
            this.lb_SummaryName.Size = new System.Drawing.Size(77, 12);
            this.lb_SummaryName.TabIndex = 14;
            this.lb_SummaryName.Text = "Summary Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 208);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 12);
            this.label1.TabIndex = 16;
            this.label1.Text = "New Power Gain";
            // 
            // tb_PowerGain
            // 
            this.tb_PowerGain.Location = new System.Drawing.Point(113, 205);
            this.tb_PowerGain.Name = "tb_PowerGain";
            this.tb_PowerGain.Size = new System.Drawing.Size(100, 21);
            this.tb_PowerGain.TabIndex = 15;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(970, 31);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(124, 35);
            this.button1.TabIndex = 17;
            this.button1.Text = "Clear";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 17);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(703, 567);
            this.dataGridView1.TabIndex = 0;
            // 
            // FrmOfflineCal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1147, 736);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tb_PowerGain);
            this.Controls.Add(this.lb_SummaryName);
            this.Controls.Add(this.tb_SummaryName);
            this.Controls.Add(this.dgv_Path);
            this.Controls.Add(this.customGroupBox1);
            this.Controls.Add(this.cbx_FFP);
            this.Controls.Add(this.cbx_OSA);
            this.Controls.Add(this.cbx_LIV);
            this.Controls.Add(this.btn_CalL);
            this.Controls.Add(this.btn_CalR);
            this.Name = "FrmOfflineCal";
            this.Text = "FrmOfflineCal";
            this.Load += new System.EventHandler(this.FrmOfflineCal_Load);
            this.customGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_R_LIV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Path)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_CalR;
        private System.Windows.Forms.Button btn_CalL;
        private System.Windows.Forms.CheckBox cbx_LIV;
        private System.Windows.Forms.CheckBox cbx_OSA;
        private System.Windows.Forms.CheckBox cbx_FFP;
        private GroupBox customGroupBox1;
        private System.Windows.Forms.DataGridView dgv_R_LIV;
        private System.Windows.Forms.DataGridView dgv_Path;
        private System.Windows.Forms.TextBox tb_SummaryName;
        private System.Windows.Forms.Label lb_SummaryName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_PowerGain;
        private System.Windows.Forms.Button button1;
        private DataGridView dataGridView1;
    }
}