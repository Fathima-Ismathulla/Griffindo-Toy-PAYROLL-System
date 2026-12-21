namespace GRIFINDOtoy
{
    partial class Form5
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
            this.gbSettings = new System.Windows.Forms.GroupBox();
            this.btnVALIDATE = new System.Windows.Forms.Button();
            this.txtDateRange = new System.Windows.Forms.TextBox();
            this.txtNoLeaves = new System.Windows.Forms.TextBox();
            this.dtEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtBeginDate = new System.Windows.Forms.DateTimePicker();
            this.lblDateRange = new System.Windows.Forms.Label();
            this.lblNoLeaves = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.lblBeginDate = new System.Windows.Forms.Label();
            this.gbEmployee = new System.Windows.Forms.GroupBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtOThourlyrate = new System.Windows.Forms.TextBox();
            this.txtAllowance = new System.Windows.Forms.TextBox();
            this.txtMonthlySalary = new System.Windows.Forms.TextBox();
            this.lblOThourlyrate = new System.Windows.Forms.Label();
            this.lblAllowance = new System.Windows.Forms.Label();
            this.lblMonthlySalary = new System.Windows.Forms.Label();
            this.cmbEmpoyeeID = new System.Windows.Forms.ComboBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblmplyID = new System.Windows.Forms.Label();
            this.gbSalary = new System.Windows.Forms.GroupBox();
            this.txtGovTax = new System.Windows.Forms.TextBox();
            this.btnCULCULATE = new System.Windows.Forms.Button();
            this.lblGovTax = new System.Windows.Forms.Label();
            this.txtOverallAttandance = new System.Windows.Forms.TextBox();
            this.txtOThour = new System.Windows.Forms.TextBox();
            this.txtNoHoliday = new System.Windows.Forms.TextBox();
            this.txtDayAbsents = new System.Windows.Forms.TextBox();
            this.txtLeaveTaken = new System.Windows.Forms.TextBox();
            this.lblOverallAttendance = new System.Windows.Forms.Label();
            this.lblOThour = new System.Windows.Forms.Label();
            this.lblNoHoliday = new System.Windows.Forms.Label();
            this.lblDyAbsents = new System.Windows.Forms.Label();
            this.lblLeaveTaken = new System.Windows.Forms.Label();
            this.gbCalculater = new System.Windows.Forms.GroupBox();
            this.txtGrossPay = new System.Windows.Forms.TextBox();
            this.txtNoPay = new System.Windows.Forms.TextBox();
            this.btnADDTOSALARY = new System.Windows.Forms.Button();
            this.txtBasePay = new System.Windows.Forms.TextBox();
            this.lblGrossPay = new System.Windows.Forms.Label();
            this.lblNoPay = new System.Windows.Forms.Label();
            this.lblBasePay = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnGENERATEREPORT = new System.Windows.Forms.Button();
            this.gbSettings.SuspendLayout();
            this.gbEmployee.SuspendLayout();
            this.gbSalary.SuspendLayout();
            this.gbCalculater.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbSettings
            // 
            this.gbSettings.Controls.Add(this.btnVALIDATE);
            this.gbSettings.Controls.Add(this.txtDateRange);
            this.gbSettings.Controls.Add(this.txtNoLeaves);
            this.gbSettings.Controls.Add(this.dtEndDate);
            this.gbSettings.Controls.Add(this.dtBeginDate);
            this.gbSettings.Controls.Add(this.lblDateRange);
            this.gbSettings.Controls.Add(this.lblNoLeaves);
            this.gbSettings.Controls.Add(this.lblEndDate);
            this.gbSettings.Controls.Add(this.lblBeginDate);
            this.gbSettings.Location = new System.Drawing.Point(32, 13);
            this.gbSettings.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbSettings.Name = "gbSettings";
            this.gbSettings.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbSettings.Size = new System.Drawing.Size(824, 120);
            this.gbSettings.TabIndex = 0;
            this.gbSettings.TabStop = false;
            this.gbSettings.Text = "Settings";
            // 
            // btnVALIDATE
            // 
            this.btnVALIDATE.BackColor = System.Drawing.Color.White;
            this.btnVALIDATE.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVALIDATE.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnVALIDATE.Location = new System.Drawing.Point(717, 35);
            this.btnVALIDATE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnVALIDATE.Name = "btnVALIDATE";
            this.btnVALIDATE.Size = new System.Drawing.Size(95, 38);
            this.btnVALIDATE.TabIndex = 27;
            this.btnVALIDATE.Text = "Validate";
            this.btnVALIDATE.UseVisualStyleBackColor = false;
            this.btnVALIDATE.Click += new System.EventHandler(this.btnVALIDATE_Click);
            // 
            // txtDateRange
            // 
            this.txtDateRange.Location = new System.Drawing.Point(556, 73);
            this.txtDateRange.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDateRange.Name = "txtDateRange";
            this.txtDateRange.Size = new System.Drawing.Size(136, 30);
            this.txtDateRange.TabIndex = 26;
            this.txtDateRange.TextChanged += new System.EventHandler(this.txtDateRange_TextChanged);
            // 
            // txtNoLeaves
            // 
            this.txtNoLeaves.Location = new System.Drawing.Point(556, 31);
            this.txtNoLeaves.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNoLeaves.Name = "txtNoLeaves";
            this.txtNoLeaves.Size = new System.Drawing.Size(136, 30);
            this.txtNoLeaves.TabIndex = 25;
            // 
            // dtEndDate
            // 
            this.dtEndDate.Location = new System.Drawing.Point(104, 73);
            this.dtEndDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtEndDate.Name = "dtEndDate";
            this.dtEndDate.Size = new System.Drawing.Size(283, 30);
            this.dtEndDate.TabIndex = 24;
            // 
            // dtBeginDate
            // 
            this.dtBeginDate.Location = new System.Drawing.Point(104, 35);
            this.dtBeginDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtBeginDate.Name = "dtBeginDate";
            this.dtBeginDate.Size = new System.Drawing.Size(283, 30);
            this.dtBeginDate.TabIndex = 23;
            // 
            // lblDateRange
            // 
            this.lblDateRange.AutoSize = true;
            this.lblDateRange.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateRange.Location = new System.Drawing.Point(404, 80);
            this.lblDateRange.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateRange.Name = "lblDateRange";
            this.lblDateRange.Size = new System.Drawing.Size(144, 21);
            this.lblDateRange.TabIndex = 22;
            this.lblDateRange.Text = "Cycle Date Range";
            // 
            // lblNoLeaves
            // 
            this.lblNoLeaves.AutoSize = true;
            this.lblNoLeaves.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoLeaves.Location = new System.Drawing.Point(404, 45);
            this.lblNoLeaves.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoLeaves.Name = "lblNoLeaves";
            this.lblNoLeaves.Size = new System.Drawing.Size(121, 21);
            this.lblNoLeaves.TabIndex = 21;
            this.lblNoLeaves.Text = "Leave Per Year";
            // 
            // lblEndDate
            // 
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDate.Location = new System.Drawing.Point(12, 80);
            this.lblEndDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Size = new System.Drawing.Size(79, 21);
            this.lblEndDate.TabIndex = 20;
            this.lblEndDate.Text = "End Date";
            // 
            // lblBeginDate
            // 
            this.lblBeginDate.AutoSize = true;
            this.lblBeginDate.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBeginDate.Location = new System.Drawing.Point(12, 42);
            this.lblBeginDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBeginDate.Name = "lblBeginDate";
            this.lblBeginDate.Size = new System.Drawing.Size(84, 21);
            this.lblBeginDate.TabIndex = 19;
            this.lblBeginDate.Text = "Start Date";
            // 
            // gbEmployee
            // 
            this.gbEmployee.Controls.Add(this.btnSearch);
            this.gbEmployee.Controls.Add(this.txtEmail);
            this.gbEmployee.Controls.Add(this.lblEmail);
            this.gbEmployee.Controls.Add(this.txtOThourlyrate);
            this.gbEmployee.Controls.Add(this.txtAllowance);
            this.gbEmployee.Controls.Add(this.txtMonthlySalary);
            this.gbEmployee.Controls.Add(this.lblOThourlyrate);
            this.gbEmployee.Controls.Add(this.lblAllowance);
            this.gbEmployee.Controls.Add(this.lblMonthlySalary);
            this.gbEmployee.Controls.Add(this.cmbEmpoyeeID);
            this.gbEmployee.Controls.Add(this.txtName);
            this.gbEmployee.Controls.Add(this.lblName);
            this.gbEmployee.Controls.Add(this.lblmplyID);
            this.gbEmployee.Location = new System.Drawing.Point(32, 141);
            this.gbEmployee.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbEmployee.Name = "gbEmployee";
            this.gbEmployee.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbEmployee.Size = new System.Drawing.Size(824, 202);
            this.gbEmployee.TabIndex = 1;
            this.gbEmployee.TabStop = false;
            this.gbEmployee.Text = "Employee";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnSearch.Location = new System.Drawing.Point(292, 152);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(95, 39);
            this.btnSearch.TabIndex = 83;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSEARCH_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(134, 108);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(253, 30);
            this.txtEmail.TabIndex = 82;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(12, 117);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 21);
            this.lblEmail.TabIndex = 81;
            this.lblEmail.Text = "Email";
            // 
            // txtOThourlyrate
            // 
            this.txtOThourlyrate.Location = new System.Drawing.Point(608, 65);
            this.txtOThourlyrate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtOThourlyrate.Name = "txtOThourlyrate";
            this.txtOThourlyrate.Size = new System.Drawing.Size(136, 30);
            this.txtOThourlyrate.TabIndex = 80;
            // 
            // txtAllowance
            // 
            this.txtAllowance.Location = new System.Drawing.Point(608, 108);
            this.txtAllowance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAllowance.Name = "txtAllowance";
            this.txtAllowance.Size = new System.Drawing.Size(136, 30);
            this.txtAllowance.TabIndex = 79;
            // 
            // txtMonthlySalary
            // 
            this.txtMonthlySalary.Location = new System.Drawing.Point(608, 27);
            this.txtMonthlySalary.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMonthlySalary.Name = "txtMonthlySalary";
            this.txtMonthlySalary.Size = new System.Drawing.Size(136, 30);
            this.txtMonthlySalary.TabIndex = 78;
            // 
            // lblOThourlyrate
            // 
            this.lblOThourlyrate.AutoSize = true;
            this.lblOThourlyrate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOThourlyrate.Location = new System.Drawing.Point(404, 78);
            this.lblOThourlyrate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOThourlyrate.Name = "lblOThourlyrate";
            this.lblOThourlyrate.Size = new System.Drawing.Size(196, 22);
            this.lblOThourlyrate.TabIndex = 77;
            this.lblOThourlyrate.Text = "Over Time Hourly Rate";
            // 
            // lblAllowance
            // 
            this.lblAllowance.AutoSize = true;
            this.lblAllowance.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllowance.Location = new System.Drawing.Point(404, 118);
            this.lblAllowance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAllowance.Name = "lblAllowance";
            this.lblAllowance.Size = new System.Drawing.Size(88, 21);
            this.lblAllowance.TabIndex = 76;
            this.lblAllowance.Text = "Allowance";
            // 
            // lblMonthlySalary
            // 
            this.lblMonthlySalary.AutoSize = true;
            this.lblMonthlySalary.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonthlySalary.Location = new System.Drawing.Point(404, 36);
            this.lblMonthlySalary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMonthlySalary.Name = "lblMonthlySalary";
            this.lblMonthlySalary.Size = new System.Drawing.Size(123, 21);
            this.lblMonthlySalary.TabIndex = 75;
            this.lblMonthlySalary.Text = "Monthly Salary";
            // 
            // cmbEmpoyeeID
            // 
            this.cmbEmpoyeeID.FormattingEnabled = true;
            this.cmbEmpoyeeID.Location = new System.Drawing.Point(134, 32);
            this.cmbEmpoyeeID.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbEmpoyeeID.Name = "cmbEmpoyeeID";
            this.cmbEmpoyeeID.Size = new System.Drawing.Size(253, 30);
            this.cmbEmpoyeeID.TabIndex = 74;
            this.cmbEmpoyeeID.SelectedIndexChanged += new System.EventHandler(this.cmbmplyID_SelectedIndexChanged);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(134, 70);
            this.txtName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(253, 30);
            this.txtName.TabIndex = 73;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(12, 78);
            this.lblName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(56, 22);
            this.lblName.TabIndex = 72;
            this.lblName.Text = "Name";
            // 
            // lblmplyID
            // 
            this.lblmplyID.AutoSize = true;
            this.lblmplyID.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmplyID.Location = new System.Drawing.Point(12, 40);
            this.lblmplyID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblmplyID.Name = "lblmplyID";
            this.lblmplyID.Size = new System.Drawing.Size(114, 22);
            this.lblmplyID.TabIndex = 71;
            this.lblmplyID.Text = "Employee ID";
            // 
            // gbSalary
            // 
            this.gbSalary.Controls.Add(this.txtGovTax);
            this.gbSalary.Controls.Add(this.btnCULCULATE);
            this.gbSalary.Controls.Add(this.lblGovTax);
            this.gbSalary.Controls.Add(this.txtOverallAttandance);
            this.gbSalary.Controls.Add(this.txtOThour);
            this.gbSalary.Controls.Add(this.txtNoHoliday);
            this.gbSalary.Controls.Add(this.txtDayAbsents);
            this.gbSalary.Controls.Add(this.txtLeaveTaken);
            this.gbSalary.Controls.Add(this.lblOverallAttendance);
            this.gbSalary.Controls.Add(this.lblOThour);
            this.gbSalary.Controls.Add(this.lblNoHoliday);
            this.gbSalary.Controls.Add(this.lblDyAbsents);
            this.gbSalary.Controls.Add(this.lblLeaveTaken);
            this.gbSalary.Location = new System.Drawing.Point(32, 351);
            this.gbSalary.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbSalary.Name = "gbSalary";
            this.gbSalary.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbSalary.Size = new System.Drawing.Size(415, 332);
            this.gbSalary.TabIndex = 2;
            this.gbSalary.TabStop = false;
            this.gbSalary.Text = "Salary Details";
            // 
            // txtGovTax
            // 
            this.txtGovTax.Location = new System.Drawing.Point(183, 221);
            this.txtGovTax.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtGovTax.Name = "txtGovTax";
            this.txtGovTax.Size = new System.Drawing.Size(204, 30);
            this.txtGovTax.TabIndex = 85;
            // 
            // btnCULCULATE
            // 
            this.btnCULCULATE.BackColor = System.Drawing.Color.White;
            this.btnCULCULATE.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCULCULATE.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCULCULATE.Location = new System.Drawing.Point(104, 269);
            this.btnCULCULATE.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCULCULATE.Name = "btnCULCULATE";
            this.btnCULCULATE.Size = new System.Drawing.Size(169, 47);
            this.btnCULCULATE.TabIndex = 10;
            this.btnCULCULATE.Text = "Calculate Salary ";
            this.btnCULCULATE.UseVisualStyleBackColor = false;
            this.btnCULCULATE.Click += new System.EventHandler(this.btnCULCULATE_Click);
            // 
            // lblGovTax
            // 
            this.lblGovTax.AutoSize = true;
            this.lblGovTax.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGovTax.Location = new System.Drawing.Point(13, 230);
            this.lblGovTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGovTax.Name = "lblGovTax";
            this.lblGovTax.Size = new System.Drawing.Size(97, 21);
            this.lblGovTax.TabIndex = 84;
            this.lblGovTax.Text = "Gov Tax %";
            // 
            // txtOverallAttandance
            // 
            this.txtOverallAttandance.Location = new System.Drawing.Point(183, 183);
            this.txtOverallAttandance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtOverallAttandance.Name = "txtOverallAttandance";
            this.txtOverallAttandance.Size = new System.Drawing.Size(204, 30);
            this.txtOverallAttandance.TabIndex = 9;
            // 
            // txtOThour
            // 
            this.txtOThour.Location = new System.Drawing.Point(183, 145);
            this.txtOThour.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtOThour.Name = "txtOThour";
            this.txtOThour.Size = new System.Drawing.Size(204, 30);
            this.txtOThour.TabIndex = 8;
            // 
            // txtNoHoliday
            // 
            this.txtNoHoliday.Location = new System.Drawing.Point(183, 107);
            this.txtNoHoliday.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNoHoliday.Name = "txtNoHoliday";
            this.txtNoHoliday.Size = new System.Drawing.Size(204, 30);
            this.txtNoHoliday.TabIndex = 7;
            // 
            // txtDayAbsents
            // 
            this.txtDayAbsents.Location = new System.Drawing.Point(183, 69);
            this.txtDayAbsents.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDayAbsents.Name = "txtDayAbsents";
            this.txtDayAbsents.Size = new System.Drawing.Size(204, 30);
            this.txtDayAbsents.TabIndex = 6;
            // 
            // txtLeaveTaken
            // 
            this.txtLeaveTaken.Location = new System.Drawing.Point(183, 31);
            this.txtLeaveTaken.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLeaveTaken.Name = "txtLeaveTaken";
            this.txtLeaveTaken.Size = new System.Drawing.Size(204, 30);
            this.txtLeaveTaken.TabIndex = 5;
            // 
            // lblOverallAttendance
            // 
            this.lblOverallAttendance.AutoSize = true;
            this.lblOverallAttendance.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverallAttendance.Location = new System.Drawing.Point(12, 191);
            this.lblOverallAttendance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOverallAttendance.Name = "lblOverallAttendance";
            this.lblOverallAttendance.Size = new System.Drawing.Size(163, 22);
            this.lblOverallAttendance.TabIndex = 4;
            this.lblOverallAttendance.Text = "Overall Attendance";
            // 
            // lblOThour
            // 
            this.lblOThour.AutoSize = true;
            this.lblOThour.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOThour.Location = new System.Drawing.Point(12, 153);
            this.lblOThour.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOThour.Name = "lblOThour";
            this.lblOThour.Size = new System.Drawing.Size(153, 22);
            this.lblOThour.TabIndex = 3;
            this.lblOThour.Text = "Over Time Hours ";
            // 
            // lblNoHoliday
            // 
            this.lblNoHoliday.AutoSize = true;
            this.lblNoHoliday.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoHoliday.Location = new System.Drawing.Point(12, 115);
            this.lblNoHoliday.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoHoliday.Name = "lblNoHoliday";
            this.lblNoHoliday.Size = new System.Drawing.Size(139, 22);
            this.lblNoHoliday.TabIndex = 2;
            this.lblNoHoliday.Text = "Holidays Taken ";
            // 
            // lblDyAbsents
            // 
            this.lblDyAbsents.AutoSize = true;
            this.lblDyAbsents.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDyAbsents.Location = new System.Drawing.Point(12, 75);
            this.lblDyAbsents.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDyAbsents.Name = "lblDyAbsents";
            this.lblDyAbsents.Size = new System.Drawing.Size(109, 22);
            this.lblDyAbsents.TabIndex = 1;
            this.lblDyAbsents.Text = "Days Absent";
            // 
            // lblLeaveTaken
            // 
            this.lblLeaveTaken.AutoSize = true;
            this.lblLeaveTaken.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeaveTaken.Location = new System.Drawing.Point(12, 40);
            this.lblLeaveTaken.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLeaveTaken.Name = "lblLeaveTaken";
            this.lblLeaveTaken.Size = new System.Drawing.Size(112, 21);
            this.lblLeaveTaken.TabIndex = 0;
            this.lblLeaveTaken.Text = "Leaves Taken";
            // 
            // gbCalculater
            // 
            this.gbCalculater.Controls.Add(this.txtGrossPay);
            this.gbCalculater.Controls.Add(this.txtNoPay);
            this.gbCalculater.Controls.Add(this.txtBasePay);
            this.gbCalculater.Controls.Add(this.lblGrossPay);
            this.gbCalculater.Controls.Add(this.lblNoPay);
            this.gbCalculater.Controls.Add(this.lblBasePay);
            this.gbCalculater.Location = new System.Drawing.Point(465, 354);
            this.gbCalculater.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbCalculater.Name = "gbCalculater";
            this.gbCalculater.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbCalculater.Size = new System.Drawing.Size(391, 155);
            this.gbCalculater.TabIndex = 3;
            this.gbCalculater.TabStop = false;
            this.gbCalculater.Text = "Caluletor";
            // 
            // txtGrossPay
            // 
            this.txtGrossPay.Location = new System.Drawing.Point(112, 107);
            this.txtGrossPay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtGrossPay.Name = "txtGrossPay";
            this.txtGrossPay.Size = new System.Drawing.Size(209, 30);
            this.txtGrossPay.TabIndex = 7;
            // 
            // txtNoPay
            // 
            this.txtNoPay.Location = new System.Drawing.Point(112, 69);
            this.txtNoPay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtNoPay.Name = "txtNoPay";
            this.txtNoPay.Size = new System.Drawing.Size(209, 30);
            this.txtNoPay.TabIndex = 6;
            // 
            // btnADDTOSALARY
            // 
            this.btnADDTOSALARY.BackColor = System.Drawing.Color.White;
            this.btnADDTOSALARY.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnADDTOSALARY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnADDTOSALARY.Location = new System.Drawing.Point(465, 526);
            this.btnADDTOSALARY.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnADDTOSALARY.Name = "btnADDTOSALARY";
            this.btnADDTOSALARY.Size = new System.Drawing.Size(136, 49);
            this.btnADDTOSALARY.TabIndex = 5;
            this.btnADDTOSALARY.Text = "Add to Salary";
            this.btnADDTOSALARY.UseVisualStyleBackColor = false;
            this.btnADDTOSALARY.Click += new System.EventHandler(this.btnAddToSalary_Click);
            // 
            // txtBasePay
            // 
            this.txtBasePay.Location = new System.Drawing.Point(112, 31);
            this.txtBasePay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBasePay.Name = "txtBasePay";
            this.txtBasePay.Size = new System.Drawing.Size(209, 30);
            this.txtBasePay.TabIndex = 4;
            // 
            // lblGrossPay
            // 
            this.lblGrossPay.AutoSize = true;
            this.lblGrossPay.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrossPay.Location = new System.Drawing.Point(15, 116);
            this.lblGrossPay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGrossPay.Name = "lblGrossPay";
            this.lblGrossPay.Size = new System.Drawing.Size(89, 21);
            this.lblGrossPay.TabIndex = 3;
            this.lblGrossPay.Text = "Gross Pay";
            // 
            // lblNoPay
            // 
            this.lblNoPay.AutoSize = true;
            this.lblNoPay.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoPay.Location = new System.Drawing.Point(15, 76);
            this.lblNoPay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNoPay.Name = "lblNoPay";
            this.lblNoPay.Size = new System.Drawing.Size(66, 21);
            this.lblNoPay.TabIndex = 2;
            this.lblNoPay.Text = "No Pay";
            // 
            // lblBasePay
            // 
            this.lblBasePay.AutoSize = true;
            this.lblBasePay.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasePay.Location = new System.Drawing.Point(15, 40);
            this.lblBasePay.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBasePay.Name = "lblBasePay";
            this.lblBasePay.Size = new System.Drawing.Size(79, 21);
            this.lblBasePay.TabIndex = 0;
            this.lblBasePay.Text = "Base Pay";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnBack.Location = new System.Drawing.Point(788, 528);
            this.btnBack.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(68, 47);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnGENERATEREPORT
            // 
            this.btnGENERATEREPORT.BackColor = System.Drawing.Color.White;
            this.btnGENERATEREPORT.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGENERATEREPORT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnGENERATEREPORT.Location = new System.Drawing.Point(609, 526);
            this.btnGENERATEREPORT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGENERATEREPORT.Name = "btnGENERATEREPORT";
            this.btnGENERATEREPORT.Size = new System.Drawing.Size(171, 49);
            this.btnGENERATEREPORT.TabIndex = 4;
            this.btnGENERATEREPORT.Text = "Generate Report ";
            this.btnGENERATEREPORT.UseVisualStyleBackColor = false;
            this.btnGENERATEREPORT.Click += new System.EventHandler(this.btnGENERATEREPORT_Click);
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(901, 710);
            this.Controls.Add(this.btnGENERATEREPORT);
            this.Controls.Add(this.gbCalculater);
            this.Controls.Add(this.btnADDTOSALARY);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.gbSalary);
            this.Controls.Add(this.gbEmployee);
            this.Controls.Add(this.gbSettings);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form5";
            this.Text = "Salary";
            this.Load += new System.EventHandler(this.Form5_Load);
            this.gbSettings.ResumeLayout(false);
            this.gbSettings.PerformLayout();
            this.gbEmployee.ResumeLayout(false);
            this.gbEmployee.PerformLayout();
            this.gbSalary.ResumeLayout(false);
            this.gbSalary.PerformLayout();
            this.gbCalculater.ResumeLayout(false);
            this.gbCalculater.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSettings;
        private System.Windows.Forms.GroupBox gbEmployee;
        private System.Windows.Forms.GroupBox gbSalary;
        private System.Windows.Forms.GroupBox gbCalculater;
        private System.Windows.Forms.Button btnADDTOSALARY;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnVALIDATE;
        private System.Windows.Forms.TextBox txtDateRange;
        private System.Windows.Forms.TextBox txtNoLeaves;
        private System.Windows.Forms.DateTimePicker dtEndDate;
        private System.Windows.Forms.DateTimePicker dtBeginDate;
        private System.Windows.Forms.Label lblDateRange;
        private System.Windows.Forms.Label lblNoLeaves;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.Label lblBeginDate;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtOThourlyrate;
        private System.Windows.Forms.TextBox txtAllowance;
        private System.Windows.Forms.TextBox txtMonthlySalary;
        private System.Windows.Forms.Label lblOThourlyrate;
        private System.Windows.Forms.Label lblAllowance;
        private System.Windows.Forms.Label lblMonthlySalary;
        private System.Windows.Forms.ComboBox cmbEmpoyeeID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblmplyID;
        private System.Windows.Forms.TextBox txtOverallAttandance;
        private System.Windows.Forms.TextBox txtOThour;
        private System.Windows.Forms.TextBox txtNoHoliday;
        private System.Windows.Forms.TextBox txtDayAbsents;
        private System.Windows.Forms.TextBox txtLeaveTaken;
        private System.Windows.Forms.Label lblOverallAttendance;
        private System.Windows.Forms.Label lblOThour;
        private System.Windows.Forms.Label lblNoHoliday;
        private System.Windows.Forms.Label lblDyAbsents;
        private System.Windows.Forms.Label lblLeaveTaken;
        private System.Windows.Forms.Button btnCULCULATE;
        private System.Windows.Forms.TextBox txtGrossPay;
        private System.Windows.Forms.TextBox txtNoPay;
        private System.Windows.Forms.TextBox txtBasePay;
        private System.Windows.Forms.Label lblGrossPay;
        private System.Windows.Forms.Label lblNoPay;
        private System.Windows.Forms.Label lblBasePay;
        private System.Windows.Forms.Button btnGENERATEREPORT;
        private System.Windows.Forms.TextBox txtGovTax;
        private System.Windows.Forms.Label lblGovTax;
    }
}