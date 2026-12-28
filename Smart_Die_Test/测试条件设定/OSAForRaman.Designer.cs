namespace Smart_Die_Test
{
    partial class OSAForRaman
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nud_Speed = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.cobx_Sensitivity = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nud_Resolution = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label46 = new System.Windows.Forms.Label();
            this.nud_Span = new System.Windows.Forms.NumericUpDown();
            this.label47 = new System.Windows.Forms.Label();
            this.cbb_EnableRoughScan = new System.Windows.Forms.CheckBox();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Speed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Resolution)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Span)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nud_Speed);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.cobx_Sensitivity);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.nud_Resolution);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label46);
            this.groupBox2.Controls.Add(this.nud_Span);
            this.groupBox2.Controls.Add(this.label47);
            this.groupBox2.Font = new System.Drawing.Font("宋体", 10.5F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.Location = new System.Drawing.Point(12, 34);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(262, 293);
            this.groupBox2.TabIndex = 70;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Rough Scan Setting";
            // 
            // nud_Speed
            // 
            this.nud_Speed.DecimalPlaces = 2;
            this.nud_Speed.Font = new System.Drawing.Font("宋体", 9F);
            this.nud_Speed.Location = new System.Drawing.Point(94, 103);
            this.nud_Speed.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nud_Speed.Name = "nud_Speed";
            this.nud_Speed.Size = new System.Drawing.Size(77, 21);
            this.nud_Speed.TabIndex = 72;
            this.nud_Speed.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 9F);
            this.label4.Location = new System.Drawing.Point(6, 108);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 12);
            this.label4.TabIndex = 71;
            this.label4.Text = "Sweep Speed:";
            // 
            // cobx_Sensitivity
            // 
            this.cobx_Sensitivity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cobx_Sensitivity.FormattingEnabled = true;
            this.cobx_Sensitivity.Items.AddRange(new object[] {
            "NORMal",
            "MID",
            "HIGH1"});
            this.cobx_Sensitivity.Location = new System.Drawing.Point(94, 140);
            this.cobx_Sensitivity.Name = "cobx_Sensitivity";
            this.cobx_Sensitivity.Size = new System.Drawing.Size(77, 22);
            this.cobx_Sensitivity.TabIndex = 70;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 9F);
            this.label3.Location = new System.Drawing.Point(6, 145);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 69;
            this.label3.Text = "Sensitivity:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 9F);
            this.label1.Location = new System.Drawing.Point(177, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 12);
            this.label1.TabIndex = 68;
            this.label1.Text = "nm";
            // 
            // nud_Resolution
            // 
            this.nud_Resolution.DecimalPlaces = 2;
            this.nud_Resolution.Font = new System.Drawing.Font("宋体", 9F);
            this.nud_Resolution.Location = new System.Drawing.Point(94, 66);
            this.nud_Resolution.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nud_Resolution.Name = "nud_Resolution";
            this.nud_Resolution.Size = new System.Drawing.Size(77, 21);
            this.nud_Resolution.TabIndex = 67;
            this.nud_Resolution.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 9F);
            this.label2.Location = new System.Drawing.Point(6, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 12);
            this.label2.TabIndex = 66;
            this.label2.Text = "Resolution:";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.Font = new System.Drawing.Font("宋体", 9F);
            this.label46.Location = new System.Drawing.Point(177, 34);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(17, 12);
            this.label46.TabIndex = 65;
            this.label46.Text = "nm";
            // 
            // nud_Span
            // 
            this.nud_Span.DecimalPlaces = 2;
            this.nud_Span.Font = new System.Drawing.Font("宋体", 9F);
            this.nud_Span.Location = new System.Drawing.Point(94, 29);
            this.nud_Span.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nud_Span.Name = "nud_Span";
            this.nud_Span.Size = new System.Drawing.Size(77, 21);
            this.nud_Span.TabIndex = 64;
            this.nud_Span.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.Font = new System.Drawing.Font("宋体", 9F);
            this.label47.Location = new System.Drawing.Point(6, 34);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(35, 12);
            this.label47.TabIndex = 63;
            this.label47.Text = "Span:";
            // 
            // cbb_EnableRoughScan
            // 
            this.cbb_EnableRoughScan.AutoSize = true;
            this.cbb_EnableRoughScan.Location = new System.Drawing.Point(20, 12);
            this.cbb_EnableRoughScan.Name = "cbb_EnableRoughScan";
            this.cbb_EnableRoughScan.Size = new System.Drawing.Size(126, 16);
            this.cbb_EnableRoughScan.TabIndex = 71;
            this.cbb_EnableRoughScan.Text = "Enable Rough Scan";
            this.cbb_EnableRoughScan.UseVisualStyleBackColor = true;
            this.cbb_EnableRoughScan.Click += new System.EventHandler(this.cbb_EnableRoughScan_Click);
            // 
            // OSAForRaman
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(286, 339);
            this.Controls.Add(this.cbb_EnableRoughScan);
            this.Controls.Add(this.groupBox2);
            this.Name = "OSAForRaman";
            this.Text = "ParameterForRaman";
            this.Shown += new System.EventHandler(this.OSAForRaman_Shown);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Speed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Resolution)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Span)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.NumericUpDown nud_Span;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_Resolution;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cobx_Sensitivity;
        private System.Windows.Forms.CheckBox cbb_EnableRoughScan;
        private System.Windows.Forms.NumericUpDown nud_Speed;
        private System.Windows.Forms.Label label4;
    }
}