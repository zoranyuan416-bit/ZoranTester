namespace Smart_Die_Test
{
    partial class ucFixInfor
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cbx_Select = new System.Windows.Forms.CheckBox();
            this.chkbtn_StatusChange = new System.Windows.Forms.CheckBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbx_Select
            // 
            this.cbx_Select.Location = new System.Drawing.Point(7, 4);
            this.cbx_Select.Name = "cbx_Select";
            this.cbx_Select.Size = new System.Drawing.Size(15, 15);
            this.cbx_Select.TabIndex = 0;
            this.cbx_Select.UseVisualStyleBackColor = true;
            this.cbx_Select.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // chkbtn_StatusChange
            // 
            this.chkbtn_StatusChange.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkbtn_StatusChange.BackColor = System.Drawing.Color.Gray;
            this.chkbtn_StatusChange.Location = new System.Drawing.Point(7, 24);
            this.chkbtn_StatusChange.Margin = new System.Windows.Forms.Padding(2);
            this.chkbtn_StatusChange.Name = "chkbtn_StatusChange";
            this.chkbtn_StatusChange.Size = new System.Drawing.Size(11, 12);
            this.chkbtn_StatusChange.TabIndex = 2;
            this.chkbtn_StatusChange.UseVisualStyleBackColor = false;
            this.chkbtn_StatusChange.CheckedChanged += new System.EventHandler(this.chkbtn_StatusChange_CheckedChanged);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.cbx_Select);
            this.splitContainer1.Panel1.Controls.Add(this.chkbtn_StatusChange);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panel1);
            this.splitContainer1.Size = new System.Drawing.Size(647, 111);
            this.splitContainer1.SplitterDistance = 41;
            this.splitContainer1.TabIndex = 3;
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(602, 111);
            this.panel1.TabIndex = 0;
            // 
            // ucFixInfor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Name = "ucFixInfor";
            this.Size = new System.Drawing.Size(647, 111);
            this.Load += new System.EventHandler(this.ucFixInfor_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.CheckBox cbx_Select;
        public System.Windows.Forms.CheckBox chkbtn_StatusChange;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel1;
    }
}
