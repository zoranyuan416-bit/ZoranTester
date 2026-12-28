
namespace Smart_Die_Test
{
    partial class FrmAllDataDgv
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAllDataDgv));
            this.tabcontrol1 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dgvTotalSumData = new System.Windows.Forms.DataGridView();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dgvLeftSumData = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvRightSumData = new System.Windows.Forms.DataGridView();
            this.tabcontrol1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalSumData)).BeginInit();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeftSumData)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRightSumData)).BeginInit();
            this.SuspendLayout();
            // 
            // tabcontrol1
            // 
            resources.ApplyResources(this.tabcontrol1, "tabcontrol1");
            this.tabcontrol1.Controls.Add(this.tabPage3);
            this.tabcontrol1.Controls.Add(this.tabPage1);
            this.tabcontrol1.Controls.Add(this.tabPage2);
            this.tabcontrol1.Name = "tabcontrol1";
            this.tabcontrol1.SelectedIndex = 0;
            // 
            // tabPage3
            // 
            resources.ApplyResources(this.tabPage3, "tabPage3");
            this.tabPage3.Controls.Add(this.dgvTotalSumData);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvTotalSumData
            // 
            resources.ApplyResources(this.dgvTotalSumData, "dgvTotalSumData");
            this.dgvTotalSumData.AllowUserToAddRows = false;
            this.dgvTotalSumData.AllowUserToDeleteRows = false;
            this.dgvTotalSumData.AllowUserToResizeRows = false;
            this.dgvTotalSumData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTotalSumData.Name = "dgvTotalSumData";
            this.dgvTotalSumData.ReadOnly = true;
            this.dgvTotalSumData.RowTemplate.Height = 23;
            this.dgvTotalSumData.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dataGridView5_RowPrePaint);
            // 
            // tabPage1
            // 
            resources.ApplyResources(this.tabPage1, "tabPage1");
            this.tabPage1.Controls.Add(this.dgvLeftSumData);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dgvLeftSumData
            // 
            resources.ApplyResources(this.dgvLeftSumData, "dgvLeftSumData");
            this.dgvLeftSumData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLeftSumData.Name = "dgvLeftSumData";
            this.dgvLeftSumData.ReadOnly = true;
            this.dgvLeftSumData.RowTemplate.Height = 23;
            // 
            // tabPage2
            // 
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Controls.Add(this.dgvRightSumData);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvRightSumData
            // 
            resources.ApplyResources(this.dgvRightSumData, "dgvRightSumData");
            this.dgvRightSumData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRightSumData.Name = "dgvRightSumData";
            this.dgvRightSumData.ReadOnly = true;
            this.dgvRightSumData.RowTemplate.Height = 23;
            // 
            // FrmAllDataDgv
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabcontrol1);
            this.DoubleBuffered = true;
            this.Name = "FrmAllDataDgv";
            this.Load += new System.EventHandler(this.FrmAllDataDgv_Load);
            this.tabcontrol1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTotalSumData)).EndInit();
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeftSumData)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRightSumData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabcontrol1;
        private System.Windows.Forms.TabPage tabPage1;
        internal System.Windows.Forms.DataGridView dgvLeftSumData;
        private System.Windows.Forms.TabPage tabPage2;
        internal System.Windows.Forms.DataGridView dgvRightSumData;
        private System.Windows.Forms.TabPage tabPage3;
        internal System.Windows.Forms.DataGridView dgvTotalSumData;
    }
}