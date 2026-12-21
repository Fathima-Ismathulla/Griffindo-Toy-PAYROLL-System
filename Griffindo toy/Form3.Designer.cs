namespace GRIFINDOtoy
{
    partial class Form3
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
            this.cmbmplyID = new System.Windows.Forms.ComboBox();
            this.btnVIEWALL = new System.Windows.Forms.Button();
            this.txtNIC = new System.Windows.Forms.TextBox();
            this.lblNIC = new System.Windows.Forms.Label();
            this.dtDOB = new System.Windows.Forms.DateTimePicker();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.rdbFemale = new System.Windows.Forms.RadioButton();
            this.rdbMale = new System.Windows.Forms.RadioButton();
            this.txtOThourlyrate = new System.Windows.Forms.TextBox();
            this.txtAllowance = new System.Windows.Forms.TextBox();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.txtTelNo = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblOThourlyrate = new System.Windows.Forms.Label();
            this.btnDELETE = new System.Windows.Forms.Button();
            this.btnUPDATE = new System.Windows.Forms.Button();
            this.btnINSERT = new System.Windows.Forms.Button();
            this.btnCLEAR = new System.Windows.Forms.Button();
            this.btnSEARCH = new System.Windows.Forms.Button();
            this.lblAllowance = new System.Windows.Forms.Label();
            this.lblsalary = new System.Windows.Forms.Label();
            this.lblTelNo = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblmplyID = new System.Windows.Forms.Label();
            this.btnBACK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmbmplyID
            // 
            this.cmbmplyID.FormattingEnabled = true;
            this.cmbmplyID.Location = new System.Drawing.Point(141, 13);
            this.cmbmplyID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbmplyID.Name = "cmbmplyID";
            this.cmbmplyID.Size = new System.Drawing.Size(192, 30);
            this.cmbmplyID.TabIndex = 58;
            this.cmbmplyID.SelectedIndexChanged += new System.EventHandler(this.cmbmplyID_SelectedIndexChanged);
            // 
            // btnVIEWALL
            // 
            this.btnVIEWALL.BackColor = System.Drawing.Color.White;
            this.btnVIEWALL.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVIEWALL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnVIEWALL.Location = new System.Drawing.Point(440, 217);
            this.btnVIEWALL.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnVIEWALL.Name = "btnVIEWALL";
            this.btnVIEWALL.Size = new System.Drawing.Size(97, 34);
            this.btnVIEWALL.TabIndex = 57;
            this.btnVIEWALL.Text = "Veiw All";
            this.btnVIEWALL.UseVisualStyleBackColor = false;
            this.btnVIEWALL.Click += new System.EventHandler(this.btnVIEWALL_Click);
            // 
            // txtNIC
            // 
            this.txtNIC.Location = new System.Drawing.Point(141, 162);
            this.txtNIC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNIC.Name = "txtNIC";
            this.txtNIC.Size = new System.Drawing.Size(192, 30);
            this.txtNIC.TabIndex = 56;
            // 
            // lblNIC
            // 
            this.lblNIC.AutoSize = true;
            this.lblNIC.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNIC.Location = new System.Drawing.Point(25, 171);
            this.lblNIC.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNIC.Name = "lblNIC";
            this.lblNIC.Size = new System.Drawing.Size(42, 21);
            this.lblNIC.TabIndex = 55;
            this.lblNIC.Text = "NIC";
            // 
            // dtDOB
            // 
            this.dtDOB.Location = new System.Drawing.Point(141, 200);
            this.dtDOB.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtDOB.Name = "dtDOB";
            this.dtDOB.Size = new System.Drawing.Size(286, 30);
            this.dtDOB.TabIndex = 54;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(141, 276);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(192, 30);
            this.txtEmail.TabIndex = 53;
            // 
            // rdbFemale
            // 
            this.rdbFemale.AutoSize = true;
            this.rdbFemale.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbFemale.Location = new System.Drawing.Point(274, 128);
            this.rdbFemale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdbFemale.Name = "rdbFemale";
            this.rdbFemale.Size = new System.Drawing.Size(91, 26);
            this.rdbFemale.TabIndex = 52;
            this.rdbFemale.TabStop = true;
            this.rdbFemale.Text = "Female";
            this.rdbFemale.UseVisualStyleBackColor = true;
            // 
            // rdbMale
            // 
            this.rdbMale.AutoSize = true;
            this.rdbMale.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbMale.Location = new System.Drawing.Point(143, 128);
            this.rdbMale.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rdbMale.Name = "rdbMale";
            this.rdbMale.Size = new System.Drawing.Size(73, 26);
            this.rdbMale.TabIndex = 51;
            this.rdbMale.TabStop = true;
            this.rdbMale.Text = "Male";
            this.rdbMale.UseVisualStyleBackColor = true;
            // 
            // txtOThourlyrate
            // 
            this.txtOThourlyrate.Location = new System.Drawing.Point(628, 51);
            this.txtOThourlyrate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtOThourlyrate.Name = "txtOThourlyrate";
            this.txtOThourlyrate.Size = new System.Drawing.Size(136, 30);
            this.txtOThourlyrate.TabIndex = 50;
            // 
            // txtAllowance
            // 
            this.txtAllowance.Location = new System.Drawing.Point(628, 89);
            this.txtAllowance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAllowance.Name = "txtAllowance";
            this.txtAllowance.Size = new System.Drawing.Size(136, 30);
            this.txtAllowance.TabIndex = 49;
            // 
            // txtSalary
            // 
            this.txtSalary.Location = new System.Drawing.Point(628, 13);
            this.txtSalary.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(136, 30);
            this.txtSalary.TabIndex = 48;
            // 
            // txtTelNo
            // 
            this.txtTelNo.Location = new System.Drawing.Point(141, 238);
            this.txtTelNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTelNo.Name = "txtTelNo";
            this.txtTelNo.Size = new System.Drawing.Size(192, 30);
            this.txtTelNo.TabIndex = 47;
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(141, 90);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(286, 30);
            this.txtAddress.TabIndex = 46;
            // 
            // lblDOB
            // 
            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDOB.Location = new System.Drawing.Point(20, 207);
            this.lblDOB.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(113, 21);
            this.lblDOB.TabIndex = 45;
            this.lblDOB.Text = "Dirth Of Birth";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(141, 51);
            this.txtName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(192, 30);
            this.txtName.TabIndex = 44;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(25, 285);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 21);
            this.lblEmail.TabIndex = 43;
            this.lblEmail.Text = "Email";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGender.Location = new System.Drawing.Point(25, 133);
            this.lblGender.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(65, 21);
            this.lblGender.TabIndex = 42;
            this.lblGender.Text = "Gender";
            // 
            // lblOThourlyrate
            // 
            this.lblOThourlyrate.AutoSize = true;
            this.lblOThourlyrate.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOThourlyrate.Location = new System.Drawing.Point(435, 60);
            this.lblOThourlyrate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOThourlyrate.Name = "lblOThourlyrate";
            this.lblOThourlyrate.Size = new System.Drawing.Size(185, 21);
            this.lblOThourlyrate.TabIndex = 41;
            this.lblOThourlyrate.Text = "Over Time Rate-Hourly";
            // 
            // btnDELETE
            // 
            this.btnDELETE.BackColor = System.Drawing.Color.White;
            this.btnDELETE.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDELETE.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnDELETE.Location = new System.Drawing.Point(717, 133);
            this.btnDELETE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDELETE.Name = "btnDELETE";
            this.btnDELETE.Size = new System.Drawing.Size(80, 34);
            this.btnDELETE.TabIndex = 40;
            this.btnDELETE.Text = "Delete";
            this.btnDELETE.UseVisualStyleBackColor = false;
            this.btnDELETE.Click += new System.EventHandler(this.btnDELETE_Click);
            // 
            // btnUPDATE
            // 
            this.btnUPDATE.BackColor = System.Drawing.Color.White;
            this.btnUPDATE.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUPDATE.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnUPDATE.Location = new System.Drawing.Point(624, 133);
            this.btnUPDATE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnUPDATE.Name = "btnUPDATE";
            this.btnUPDATE.Size = new System.Drawing.Size(85, 34);
            this.btnUPDATE.TabIndex = 39;
            this.btnUPDATE.Text = "Update";
            this.btnUPDATE.UseVisualStyleBackColor = false;
            this.btnUPDATE.Click += new System.EventHandler(this.btnUPDATE_Click);
            // 
            // btnINSERT
            // 
            this.btnINSERT.BackColor = System.Drawing.Color.White;
            this.btnINSERT.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnINSERT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnINSERT.Location = new System.Drawing.Point(532, 133);
            this.btnINSERT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnINSERT.Name = "btnINSERT";
            this.btnINSERT.Size = new System.Drawing.Size(84, 34);
            this.btnINSERT.TabIndex = 38;
            this.btnINSERT.Text = "Insert";
            this.btnINSERT.UseVisualStyleBackColor = false;
            this.btnINSERT.Click += new System.EventHandler(this.btnINSERT_Click);
            // 
            // btnCLEAR
            // 
            this.btnCLEAR.BackColor = System.Drawing.Color.White;
            this.btnCLEAR.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCLEAR.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCLEAR.Location = new System.Drawing.Point(440, 175);
            this.btnCLEAR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCLEAR.Name = "btnCLEAR";
            this.btnCLEAR.Size = new System.Drawing.Size(65, 34);
            this.btnCLEAR.TabIndex = 37;
            this.btnCLEAR.Text = "Clear";
            this.btnCLEAR.UseVisualStyleBackColor = false;
            this.btnCLEAR.Click += new System.EventHandler(this.btnCLEAR_Click);
            // 
            // btnSEARCH
            // 
            this.btnSEARCH.BackColor = System.Drawing.Color.White;
            this.btnSEARCH.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSEARCH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnSEARCH.Location = new System.Drawing.Point(440, 133);
            this.btnSEARCH.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSEARCH.Name = "btnSEARCH";
            this.btnSEARCH.Size = new System.Drawing.Size(84, 34);
            this.btnSEARCH.TabIndex = 36;
            this.btnSEARCH.Text = "Search";
            this.btnSEARCH.UseVisualStyleBackColor = false;
            this.btnSEARCH.Click += new System.EventHandler(this.btnSEARCH_Click);
            // 
            // lblAllowance
            // 
            this.lblAllowance.AutoSize = true;
            this.lblAllowance.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllowance.Location = new System.Drawing.Point(436, 99);
            this.lblAllowance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAllowance.Name = "lblAllowance";
            this.lblAllowance.Size = new System.Drawing.Size(88, 21);
            this.lblAllowance.TabIndex = 35;
            this.lblAllowance.Text = "Allowance";
            // 
            // lblsalary
            // 
            this.lblsalary.AutoSize = true;
            this.lblsalary.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsalary.Location = new System.Drawing.Point(436, 22);
            this.lblsalary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblsalary.Name = "lblsalary";
            this.lblsalary.Size = new System.Drawing.Size(123, 21);
            this.lblsalary.TabIndex = 34;
            this.lblsalary.Text = "Monthly Salary";
            // 
            // lblTelNo
            // 
            this.lblTelNo.AutoSize = true;
            this.lblTelNo.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelNo.Location = new System.Drawing.Point(25, 247);
            this.lblTelNo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTelNo.Name = "lblTelNo";
            this.lblTelNo.Size = new System.Drawing.Size(74, 21);
            this.lblTelNo.TabIndex = 33;
            this.lblTelNo.Text = "Contact ";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.Location = new System.Drawing.Point(25, 99);
            this.lblAddress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(73, 21);
            this.lblAddress.TabIndex = 32;
            this.lblAddress.Text = "Address";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(25, 60);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(53, 21);
            this.lblName.TabIndex = 31;
            this.lblName.Text = "Name";
            // 
            // lblmplyID
            // 
            this.lblmplyID.AutoSize = true;
            this.lblmplyID.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmplyID.Location = new System.Drawing.Point(25, 23);
            this.lblmplyID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblmplyID.Name = "lblmplyID";
            this.lblmplyID.Size = new System.Drawing.Size(108, 21);
            this.lblmplyID.TabIndex = 30;
            this.lblmplyID.Text = "Employee ID";
            // 
            // btnBACK
            // 
            this.btnBACK.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBACK.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnBACK.Location = new System.Drawing.Point(440, 259);
            this.btnBACK.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBACK.Name = "btnBACK";
            this.btnBACK.Size = new System.Drawing.Size(84, 34);
            this.btnBACK.TabIndex = 59;
            this.btnBACK.Text = "Back";
            this.btnBACK.UseVisualStyleBackColor = true;
            this.btnBACK.Click += new System.EventHandler(this.btnBACK_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 321);
            this.Controls.Add(this.btnBACK);
            this.Controls.Add(this.cmbmplyID);
            this.Controls.Add(this.btnVIEWALL);
            this.Controls.Add(this.txtNIC);
            this.Controls.Add(this.lblNIC);
            this.Controls.Add(this.dtDOB);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.rdbFemale);
            this.Controls.Add(this.rdbMale);
            this.Controls.Add(this.txtOThourlyrate);
            this.Controls.Add(this.txtAllowance);
            this.Controls.Add(this.txtSalary);
            this.Controls.Add(this.txtTelNo);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.lblDOB);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.lblOThourlyrate);
            this.Controls.Add(this.btnDELETE);
            this.Controls.Add(this.btnUPDATE);
            this.Controls.Add(this.btnINSERT);
            this.Controls.Add(this.btnCLEAR);
            this.Controls.Add(this.btnSEARCH);
            this.Controls.Add(this.lblAllowance);
            this.Controls.Add(this.lblsalary);
            this.Controls.Add(this.lblTelNo);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblmplyID);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form3";
            this.Text = "Employee";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbmplyID;
        private System.Windows.Forms.Button btnVIEWALL;
        private System.Windows.Forms.TextBox txtNIC;
        private System.Windows.Forms.Label lblNIC;
        private System.Windows.Forms.DateTimePicker dtDOB;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.RadioButton rdbFemale;
        private System.Windows.Forms.RadioButton rdbMale;
        private System.Windows.Forms.TextBox txtOThourlyrate;
        private System.Windows.Forms.TextBox txtAllowance;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.TextBox txtTelNo;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblOThourlyrate;
        private System.Windows.Forms.Button btnDELETE;
        private System.Windows.Forms.Button btnUPDATE;
        private System.Windows.Forms.Button btnINSERT;
        private System.Windows.Forms.Button btnCLEAR;
        private System.Windows.Forms.Button btnSEARCH;
        private System.Windows.Forms.Label lblAllowance;
        private System.Windows.Forms.Label lblsalary;
        private System.Windows.Forms.Label lblTelNo;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblmplyID;
        private System.Windows.Forms.Button btnBACK;
    }
}