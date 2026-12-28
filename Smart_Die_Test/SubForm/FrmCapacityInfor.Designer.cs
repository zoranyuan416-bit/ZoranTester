namespace Smart_Die_Test.SubForm
{
    partial class FrmCapacityInfor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCapacityInfor));
            this.ucProductionCount1 = new Smart_Die_Test.ucProductionCount();
            this.SuspendLayout();
            // 
            // ucProductionCount1
            // 
            this.ucProductionCount1.BackColor = System.Drawing.Color.Transparent;
            resources.ApplyResources(this.ucProductionCount1, "ucProductionCount1");
            this.ucProductionCount1.Name = "ucProductionCount1";
            // 
            // FrmCapacityInfor
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ucProductionCount1);
            this.Name = "FrmCapacityInfor";
            this.Load += new System.EventHandler(this.FrmCapacityInfor_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public ucProductionCount ucProductionCount1;
    }
}