
namespace Smart_Die_Test
{
    partial class TemperatureDisplay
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_TargetTempMin = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_CurrentTemp = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_TargetTempMax = new System.Windows.Forms.TextBox();
            this.tmrKill = new System.Windows.Forms.Timer(this.components);
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_CurrentTemp_LS = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_TargetTempMax_LS = new System.Windows.Forms.TextBox();
            this.textBox_TargetTempMin_LS = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(312, 331);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Right Target Temp.(°C):";
            // 
            // textBox_TargetTempMin
            // 
            this.textBox_TargetTempMin.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox_TargetTempMin.Font = new System.Drawing.Font("黑体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_TargetTempMin.ForeColor = System.Drawing.Color.Lime;
            this.textBox_TargetTempMin.Location = new System.Drawing.Point(523, 327);
            this.textBox_TargetTempMin.Name = "textBox_TargetTempMin";
            this.textBox_TargetTempMin.Size = new System.Drawing.Size(85, 29);
            this.textBox_TargetTempMin.TabIndex = 319;
            this.textBox_TargetTempMin.Text = "0.00";
            this.textBox_TargetTempMin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(305, 359);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(212, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "Right Current Temp.(°C):";
            // 
            // textBox_CurrentTemp
            // 
            this.textBox_CurrentTemp.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox_CurrentTemp.Font = new System.Drawing.Font("黑体", 14.25F, System.Drawing.FontStyle.Bold);
            this.textBox_CurrentTemp.ForeColor = System.Drawing.Color.Lime;
            this.textBox_CurrentTemp.Location = new System.Drawing.Point(523, 357);
            this.textBox_CurrentTemp.Name = "textBox_CurrentTemp";
            this.textBox_CurrentTemp.Size = new System.Drawing.Size(85, 29);
            this.textBox_CurrentTemp.TabIndex = 319;
            this.textBox_CurrentTemp.Text = "0.00";
            this.textBox_CurrentTemp.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(614, 335);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(19, 12);
            this.label3.TabIndex = 320;
            this.label3.Text = "--";
            // 
            // textBox_TargetTempMax
            // 
            this.textBox_TargetTempMax.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox_TargetTempMax.Font = new System.Drawing.Font("黑体", 14.25F, System.Drawing.FontStyle.Bold);
            this.textBox_TargetTempMax.ForeColor = System.Drawing.Color.Lime;
            this.textBox_TargetTempMax.Location = new System.Drawing.Point(639, 327);
            this.textBox_TargetTempMax.Name = "textBox_TargetTempMax";
            this.textBox_TargetTempMax.Size = new System.Drawing.Size(85, 29);
            this.textBox_TargetTempMax.TabIndex = 319;
            this.textBox_TargetTempMax.Text = "0.00";
            this.textBox_TargetTempMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tmrKill
            // 
            this.tmrKill.Interval = 10;
            this.tmrKill.Tick += new System.EventHandler(this.tmrKill_Tick);
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox1.Font = new System.Drawing.Font("黑体", 14.25F, System.Drawing.FontStyle.Bold);
            this.textBox1.ForeColor = System.Drawing.Color.Lime;
            this.textBox1.Location = new System.Drawing.Point(523, 407);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(85, 29);
            this.textBox1.TabIndex = 322;
            this.textBox1.Text = "0.00";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(426, 409);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 22);
            this.label4.TabIndex = 321;
            this.label4.Text = "Time(ms):";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(614, 248);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 12);
            this.label6.TabIndex = 328;
            this.label6.Text = "--";
            // 
            // textBox_CurrentTemp_LS
            // 
            this.textBox_CurrentTemp_LS.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox_CurrentTemp_LS.Font = new System.Drawing.Font("黑体", 14.25F, System.Drawing.FontStyle.Bold);
            this.textBox_CurrentTemp_LS.ForeColor = System.Drawing.Color.Lime;
            this.textBox_CurrentTemp_LS.Location = new System.Drawing.Point(523, 275);
            this.textBox_CurrentTemp_LS.Name = "textBox_CurrentTemp_LS";
            this.textBox_CurrentTemp_LS.Size = new System.Drawing.Size(85, 29);
            this.textBox_CurrentTemp_LS.TabIndex = 325;
            this.textBox_CurrentTemp_LS.Text = "0.00";
            this.textBox_CurrentTemp_LS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(319, 277);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(198, 19);
            this.label7.TabIndex = 323;
            this.label7.Text = "Left Current Temp.(°C):";
            // 
            // textBox_TargetTempMax_LS
            // 
            this.textBox_TargetTempMax_LS.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox_TargetTempMax_LS.Font = new System.Drawing.Font("黑体", 14.25F, System.Drawing.FontStyle.Bold);
            this.textBox_TargetTempMax_LS.ForeColor = System.Drawing.Color.Lime;
            this.textBox_TargetTempMax_LS.Location = new System.Drawing.Point(639, 240);
            this.textBox_TargetTempMax_LS.Name = "textBox_TargetTempMax_LS";
            this.textBox_TargetTempMax_LS.Size = new System.Drawing.Size(85, 29);
            this.textBox_TargetTempMax_LS.TabIndex = 326;
            this.textBox_TargetTempMax_LS.Text = "0.00";
            this.textBox_TargetTempMax_LS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox_TargetTempMin_LS
            // 
            this.textBox_TargetTempMin_LS.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.textBox_TargetTempMin_LS.Font = new System.Drawing.Font("黑体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.textBox_TargetTempMin_LS.ForeColor = System.Drawing.Color.Lime;
            this.textBox_TargetTempMin_LS.Location = new System.Drawing.Point(523, 240);
            this.textBox_TargetTempMin_LS.Name = "textBox_TargetTempMin_LS";
            this.textBox_TargetTempMin_LS.Size = new System.Drawing.Size(85, 29);
            this.textBox_TargetTempMin_LS.TabIndex = 327;
            this.textBox_TargetTempMin_LS.Text = "0.00";
            this.textBox_TargetTempMin_LS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.Location = new System.Drawing.Point(326, 242);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(195, 22);
            this.label8.TabIndex = 324;
            this.label8.Text = "Left Target Temp.(°C):";
            // 
            // TemperatureDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cornsilk;
            this.ClientSize = new System.Drawing.Size(1008, 729);
            this.ControlBox = false;
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_CurrentTemp_LS);
            this.Controls.Add(this.textBox_TargetTempMax_LS);
            this.Controls.Add(this.textBox_TargetTempMin_LS);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_CurrentTemp);
            this.Controls.Add(this.textBox_TargetTempMax);
            this.Controls.Add(this.textBox_TargetTempMin);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Enabled = false;
            this.Name = "TemperatureDisplay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Real Temp.";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.TemperatureDisplay_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox textBox_TargetTempMin;
        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.TextBox textBox_CurrentTemp;
        public System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox textBox_TargetTempMax;
        public System.Windows.Forms.Timer tmrKill;
        public System.Windows.Forms.TextBox textBox1;
        public System.Windows.Forms.Label label4;
        public System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox textBox_CurrentTemp_LS;
        public System.Windows.Forms.Label label7;
        public System.Windows.Forms.TextBox textBox_TargetTempMax_LS;
        public System.Windows.Forms.TextBox textBox_TargetTempMin_LS;
        public System.Windows.Forms.Label label8;
    }
}