namespace Smart_Die_Test
{
    partial class FrmSelectLoadType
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbx_BarCode = new System.Windows.Forms.TextBox();
            this.btn_Enter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(114, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Scan LoadType BarCode";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(75, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "BarCode:";
            // 
            // tbx_BarCode
            // 
            this.tbx_BarCode.Font = new System.Drawing.Font("宋体", 14.25F);
            this.tbx_BarCode.Location = new System.Drawing.Point(170, 119);
            this.tbx_BarCode.Name = "tbx_BarCode";
            this.tbx_BarCode.Size = new System.Drawing.Size(189, 29);
            this.tbx_BarCode.TabIndex = 2;
            this.tbx_BarCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbx_BarCode_KeyPress);
            // 
            // btn_Enter
            // 
            this.btn_Enter.Font = new System.Drawing.Font("宋体", 14.25F);
            this.btn_Enter.Location = new System.Drawing.Point(191, 181);
            this.btn_Enter.Name = "btn_Enter";
            this.btn_Enter.Size = new System.Drawing.Size(106, 40);
            this.btn_Enter.TabIndex = 3;
            this.btn_Enter.Text = "Enter";
            this.btn_Enter.UseVisualStyleBackColor = true;
            this.btn_Enter.Click += new System.EventHandler(this.btn_Enter_Click);
            // 
            // FrmSelectLoadType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 259);
            this.Controls.Add(this.btn_Enter);
            this.Controls.Add(this.tbx_BarCode);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmSelectLoadType";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Scan LoadType BarCode";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmSelectLoadType_FormClosing);
            this.Load += new System.EventHandler(this.FrmSelectLoadType_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbx_BarCode;
        private System.Windows.Forms.Button btn_Enter;
    }
}