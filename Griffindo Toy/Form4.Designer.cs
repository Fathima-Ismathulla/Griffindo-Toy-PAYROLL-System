namespace GRIFINDOtoy
{
    partial class Form4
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
            this.lblBeginDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblNoLeaves = new System.Windows.Forms.Label();
            this.lblDateRange = new System.Windows.Forms.Label();
            this.dtBeginDate = new System.Windows.Forms.DateTimePicker();
            this.dtEndDate = new System.Windows.Forms.DateTimePicker();
            this.txtNoLeaves = new System.Windows.Forms.TextBox();
            this.txtDateRange = new System.Windows.Forms.TextBox();
            this.btnSAVE = new System.Windows.Forms.Button();
            this.btnBACK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblBeginDate
            // 
            this.lblBeginDate.AutoSize = true;
            this.lblBeginDate.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBeginDate.Location = new System.Drawing.Point(31, 20);
            this.lblBeginDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBeginDate.Name = "lblBeginDate";
            this.lblBeginDate.Size = new System.Drawing.Size(84, 21);
            this.lblBeginDate.TabIndex = 11;
            this.lblBeginDate.Text = "Start Date";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.Location = new System.Drawing.Point(31, 92);
            this.lblEndDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(79, 21);
            this.lblEndDate.TabIndex = 12;
            this.lblEndDate.Text = "End Date";
            // 
            // lblNoLeaves
            // 
            this.lblNoLeaves.AutoSize = true;
            this.lblNoLeaves.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoLeaves.Location = new System.Drawing.Point(453, 20);
            this.lblNoLeaves.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoLeaves.Name = "lblNoLeaves";
            this.lblNoLeaves.Size = new System.Drawing.Size(129, 21);
            this.lblNoLeaves.TabIndex = 13;
            this.lblNoLeaves.Text = "Leaves Per Year";
            // 
            // lblDateRange
            // 
            this.lblDateRange.AutoSize = true;
            this.lblDateRange.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateRange.Location = new System.Drawing.Point(453, 92);
            this.lblDateRange.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateRange.Name = "lblDateRange";
            this.lblDateRange.Size = new System.Drawing.Size(144, 21);
            this.lblDateRange.TabIndex = 14;
            this.lblDateRange.Text = "Cycle Date Range";
            // 
            // dtBeginDate
            // 
            this.dtBeginDate.Location = new System.Drawing.Point(123, 20);
            this.dtBeginDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtBeginDate.Name = "dtBeginDate";
            this.dtBeginDate.Size = new System.Drawing.Size(287, 30);
            this.dtBeginDate.TabIndex = 15;
            // 
            // dtEndDate
            // 
            this.dtEndDate.Location = new System.Drawing.Point(123, 83);
            this.dtEndDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(287, 30);
            this.dtEndDate.TabIndex = 16;
            // 
            // txtNoLeaves
            // 
            this.txtNoLeaves.Location = new System.Drawing.Point(605, 13);
            this.txtNoLeaves.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNoLeaves.Name = "txtNoLeaves";
            this.txtNoLeaves.Size = new System.Drawing.Size(136, 30);
            this.txtNoLeaves.TabIndex = 17;
            // 
            // txtDateRange
            // 
            this.txtDateRange.Location = new System.Drawing.Point(605, 83);
            this.txtDateRange.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDateRange.Name = "txtDateRange";
            this.txtDateRange.Size = new System.Drawing.Size(136, 30);
            this.txtDateRange.TabIndex = 18;
            this.txtDateRange.TextChanged += new System.EventHandler(this.txtDateRange_TextChanged);
            // 
            // btnSAVE
            // 
            this.btnSAVE.BackColor = System.Drawing.Color.White;
            this.btnSAVE.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSAVE.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSAVE.Location = new System.Drawing.Point(312, 152);
            this.btnSAVE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSAVE.Name = "btnSAVE";
            this.btnSAVE.Size = new System.Drawing.Size(126, 34);
            this.btnSAVE.TabIndex = 19;
            this.btnSAVE.Text = "Save Update ";
            this.btnSAVE.UseVisualStyleBackColor = false;
            this.btnSAVE.Click += new System.EventHandler(this.btnsaveUPDATE_Click);
            // 
            // btnBACK
            // 
            this.btnBACK.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBACK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnBACK.Location = new System.Drawing.Point(328, 205);
            this.btnBACK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBACK.Name = "btnBACK";
            this.btnBACK.Size = new System.Drawing.Size(82, 34);
            this.btnBACK.TabIndex = 20;
            this.btnBACK.Text = "Back";
            this.btnBACK.UseVisualStyleBackColor = true;
            this.btnBACK.Click += new System.EventHandler(this.btnBACK_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(785, 265);
            this.Controls.Add(this.btnBACK);
            this.Controls.Add(this.btnSAVE);
            this.Controls.Add(this.txtDateRange);
            this.Controls.Add(this.txtNoLeaves);
            this.Controls.Add(this.dtEndDate);
            this.Controls.Add(this.dtBeginDate);
            this.Controls.Add(this.lblDateRange);
            this.Controls.Add(this.lblNoLeaves);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.lblBeginDate);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form4";
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBeginDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblNoLeaves;
        private System.Windows.Forms.Label lblDateRange;
        private System.Windows.Forms.DateTimePicker dtBeginDate;
        private System.Windows.Forms.DateTimePicker dtEndDate;
        private System.Windows.Forms.TextBox txtNoLeaves;
        private System.Windows.Forms.TextBox txtDateRange;
        private System.Windows.Forms.Button btnSAVE;
        private System.Windows.Forms.Button btnBACK;
    }
}