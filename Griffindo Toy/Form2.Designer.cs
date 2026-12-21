namespace GRIFINDOtoy
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.btnEmployee = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnSalary = new System.Windows.Forms.Button();
            this.pictureBoxEMPLOYEE = new System.Windows.Forms.PictureBox();
            this.pictureBoxSALARY = new System.Windows.Forms.PictureBox();
            this.pictureBoxSETTINGS = new System.Windows.Forms.PictureBox();
            this.btnBACK = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEMPLOYEE)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSALARY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSETTINGS)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEmployee
            // 
            this.btnEmployee.BackColor = System.Drawing.Color.White;
            this.btnEmployee.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmployee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnEmployee.Location = new System.Drawing.Point(31, 238);
            this.btnEmployee.Name = "btnEmployee";
            this.btnEmployee.Size = new System.Drawing.Size(141, 47);
            this.btnEmployee.TabIndex = 0;
            this.btnEmployee.Text = "Employee";
            this.btnEmployee.UseVisualStyleBackColor = false;
            this.btnEmployee.Click += new System.EventHandler(this.btnEMPLOYEE_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.White;
            this.btnSettings.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSettings.Location = new System.Drawing.Point(441, 238);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(142, 47);
            this.btnSettings.TabIndex = 1;
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSETTINGS_Click);
            // 
            // btnSalary
            // 
            this.btnSalary.BackColor = System.Drawing.Color.White;
            this.btnSalary.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSalary.Location = new System.Drawing.Point(231, 238);
            this.btnSalary.Name = "btnSalary";
            this.btnSalary.Size = new System.Drawing.Size(142, 47);
            this.btnSalary.TabIndex = 2;
            this.btnSalary.Text = "Salary";
            this.btnSalary.UseVisualStyleBackColor = false;
            this.btnSalary.Click += new System.EventHandler(this.btnSALARY_Click);
            // 
            // pictureBoxEMPLOYEE
            // 
            this.pictureBoxEMPLOYEE.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBoxEMPLOYEE.BackgroundImage")));
            this.pictureBoxEMPLOYEE.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxEMPLOYEE.Image")));
            this.pictureBoxEMPLOYEE.Location = new System.Drawing.Point(30, 117);
            this.pictureBoxEMPLOYEE.Name = "pictureBoxEMPLOYEE";
            this.pictureBoxEMPLOYEE.Size = new System.Drawing.Size(142, 93);
            this.pictureBoxEMPLOYEE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxEMPLOYEE.TabIndex = 3;
            this.pictureBoxEMPLOYEE.TabStop = false;
            // 
            // pictureBoxSALARY
            // 
            this.pictureBoxSALARY.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBoxSALARY.BackgroundImage")));
            this.pictureBoxSALARY.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxSALARY.Image")));
            this.pictureBoxSALARY.Location = new System.Drawing.Point(231, 117);
            this.pictureBoxSALARY.Name = "pictureBoxSALARY";
            this.pictureBoxSALARY.Size = new System.Drawing.Size(142, 97);
            this.pictureBoxSALARY.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSALARY.TabIndex = 4;
            this.pictureBoxSALARY.TabStop = false;
            // 
            // pictureBoxSETTINGS
            // 
            this.pictureBoxSETTINGS.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBoxSETTINGS.BackgroundImage")));
            this.pictureBoxSETTINGS.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxSETTINGS.Image")));
            this.pictureBoxSETTINGS.Location = new System.Drawing.Point(441, 118);
            this.pictureBoxSETTINGS.Name = "pictureBoxSETTINGS";
            this.pictureBoxSETTINGS.Size = new System.Drawing.Size(142, 96);
            this.pictureBoxSETTINGS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSETTINGS.TabIndex = 5;
            this.pictureBoxSETTINGS.TabStop = false;
            // 
            // btnBACK
            // 
            this.btnBACK.BackColor = System.Drawing.Color.White;
            this.btnBACK.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBACK.ForeColor = System.Drawing.Color.Black;
            this.btnBACK.Location = new System.Drawing.Point(30, 21);
            this.btnBACK.Name = "btnBACK";
            this.btnBACK.Size = new System.Drawing.Size(78, 31);
            this.btnBACK.TabIndex = 6;
            this.btnBACK.Text = "Back";
            this.btnBACK.UseVisualStyleBackColor = false;
            this.btnBACK.Click += new System.EventHandler(this.btnBACK_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(493, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 40);
            this.button1.TabIndex = 7;
            this.button1.Text = "Exit";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 330);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnBACK);
            this.Controls.Add(this.pictureBoxSETTINGS);
            this.Controls.Add(this.pictureBoxSALARY);
            this.Controls.Add(this.pictureBoxEMPLOYEE);
            this.Controls.Add(this.btnSalary);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnEmployee);
            this.Name = "Form2";
            this.Text = "mainMENU";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEMPLOYEE)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSALARY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxSETTINGS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnEmployee;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnSalary;
        private System.Windows.Forms.PictureBox pictureBoxEMPLOYEE;
        private System.Windows.Forms.PictureBox pictureBoxSALARY;
        private System.Windows.Forms.PictureBox pictureBoxSETTINGS;
        private System.Windows.Forms.Button btnBACK;
        private System.Windows.Forms.Button button1;
    }
}