namespace PayrollApplicationDevelopment
{
    partial class Form1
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
        private System.Windows.Forms.GroupBox groupBoxEmployee;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblEmpNo;
        private System.Windows.Forms.TextBox txtEmpNo;
        private System.Windows.Forms.Label lblDept;
        private System.Windows.Forms.TextBox txtDept;
        private System.Windows.Forms.Label lblDesig;
        private System.Windows.Forms.TextBox txtDesig;

        private System.Windows.Forms.GroupBox groupBoxIncome;
        private System.Windows.Forms.Label lblRateBasic;
        private System.Windows.Forms.TextBox txtRateBasic;
        private System.Windows.Forms.Label lblHrsBasic;
        private System.Windows.Forms.TextBox txtHrsBasic;
        private System.Windows.Forms.Label lblRateHonor;
        private System.Windows.Forms.TextBox txtRateHonor;
        private System.Windows.Forms.Label lblHrsHonor;
        private System.Windows.Forms.TextBox txtHrsHonor;
        private System.Windows.Forms.Label lblRateOther;
        private System.Windows.Forms.TextBox txtRateOther;
        private System.Windows.Forms.Label lblHrsOther;
        private System.Windows.Forms.TextBox txtHrsOther;

        private System.Windows.Forms.GroupBox groupBoxDeductions;
        private System.Windows.Forms.Label lblSSS;
        private System.Windows.Forms.TextBox txtSSS;
        private System.Windows.Forms.Label lblPhilHealth;
        private System.Windows.Forms.TextBox txtPhilHealth;
        private System.Windows.Forms.Label lblPagIbig;
        private System.Windows.Forms.TextBox txtPagIbig;
        private System.Windows.Forms.Label lblIncomeTax;
        private System.Windows.Forms.TextBox txtIncomeTax;

        private System.Windows.Forms.GroupBox groupBoxOtherDeds;
        private System.Windows.Forms.Label lblLoanSSS;
        private System.Windows.Forms.TextBox txtLoanSSS;
        private System.Windows.Forms.Label lblLoanPagIbig;
        private System.Windows.Forms.TextBox txtLoanPagIbig;
        private System.Windows.Forms.Label lblLoanSalary;
        private System.Windows.Forms.TextBox txtLoanSalary;
        private System.Windows.Forms.Label lblLoanOther;
        private System.Windows.Forms.TextBox txtLoanOther;

        private System.Windows.Forms.GroupBox groupBoxSummary;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.Label lblTotalDeductions;
        private System.Windows.Forms.TextBox txtTotalDeductions;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.TextBox txtNet;

        private System.Windows.Forms.Button btnGross;
        private System.Windows.Forms.Button btnNet;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnNew;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 620);
            this.Text = "Payroll Application";

            // Employee Group
            this.groupBoxEmployee = new System.Windows.Forms.GroupBox();
            this.groupBoxEmployee.Text = "Employee Basic Info";
            this.groupBoxEmployee.SetBounds(10, 10, 460, 120);

            this.lblName = new System.Windows.Forms.Label();
            this.lblName.Text = "Name:";
            this.lblName.SetBounds(10, 25, 80, 20);
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtName.SetBounds(100, 22, 340, 22);

            this.lblEmpNo = new System.Windows.Forms.Label();
            this.lblEmpNo.Text = "Employee No:";
            this.lblEmpNo.SetBounds(10, 55, 80, 20);
            this.txtEmpNo = new System.Windows.Forms.TextBox();
            this.txtEmpNo.SetBounds(100, 52, 140, 22);

            this.lblDept = new System.Windows.Forms.Label();
            this.lblDept.Text = "Department:";
            this.lblDept.SetBounds(250, 55, 80, 20);
            this.txtDept = new System.Windows.Forms.TextBox();
            this.txtDept.SetBounds(340, 52, 100, 22);

            this.lblDesig = new System.Windows.Forms.Label();
            this.lblDesig.Text = "Designation:";
            this.lblDesig.SetBounds(10, 85, 80, 20);
            this.txtDesig = new System.Windows.Forms.TextBox();
            this.txtDesig.SetBounds(100, 82, 340, 22);

            this.groupBoxEmployee.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblName, this.txtName,
                this.lblEmpNo, this.txtEmpNo,
                this.lblDept, this.txtDept,
                this.lblDesig, this.txtDesig
            });

            // Income Group
            this.groupBoxIncome = new System.Windows.Forms.GroupBox();
            this.groupBoxIncome.Text = "Income Fields";
            this.groupBoxIncome.SetBounds(10, 140, 460, 180);

            this.lblRateBasic = new System.Windows.Forms.Label();
            this.lblRateBasic.Text = "Basic Rate/hr:";
            this.lblRateBasic.SetBounds(10, 25, 90, 20);
            this.txtRateBasic = new System.Windows.Forms.TextBox();
            this.txtRateBasic.SetBounds(110, 22, 100, 22);

            this.lblHrsBasic = new System.Windows.Forms.Label();
            this.lblHrsBasic.Text = "Basic Hours:";
            this.lblHrsBasic.SetBounds(230, 25, 80, 20);
            this.txtHrsBasic = new System.Windows.Forms.TextBox();
            this.txtHrsBasic.SetBounds(320, 22, 80, 22);

            this.lblRateHonor = new System.Windows.Forms.Label();
            this.lblRateHonor.Text = "Honorarium Rate/hr:";
            this.lblRateHonor.SetBounds(10, 55, 120, 20);
            this.txtRateHonor = new System.Windows.Forms.TextBox();
            this.txtRateHonor.SetBounds(130, 52, 80, 22);

            this.lblHrsHonor = new System.Windows.Forms.Label();
            this.lblHrsHonor.Text = "Honor Hours:";
            this.lblHrsHonor.SetBounds(230, 55, 80, 20);
            this.txtHrsHonor = new System.Windows.Forms.TextBox();
            this.txtHrsHonor.SetBounds(320, 52, 80, 22);

            this.lblRateOther = new System.Windows.Forms.Label();
            this.lblRateOther.Text = "Other Rate/hr:";
            this.lblRateOther.SetBounds(10, 85, 120, 20);
            this.txtRateOther = new System.Windows.Forms.TextBox();
            this.txtRateOther.SetBounds(130, 82, 80, 22);

            this.lblHrsOther = new System.Windows.Forms.Label();
            this.lblHrsOther.Text = "Other Hours:";
            this.lblHrsOther.SetBounds(230, 85, 80, 20);
            this.txtHrsOther = new System.Windows.Forms.TextBox();
            this.txtHrsOther.SetBounds(320, 82, 80, 22);

            this.groupBoxIncome.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblRateBasic, this.txtRateBasic, this.lblHrsBasic, this.txtHrsBasic,
                this.lblRateHonor, this.txtRateHonor, this.lblHrsHonor, this.txtHrsHonor,
                this.lblRateOther, this.txtRateOther, this.lblHrsOther, this.txtHrsOther
            });

            // Deductions Group
            this.groupBoxDeductions = new System.Windows.Forms.GroupBox();
            this.groupBoxDeductions.Text = "Deductions";
            this.groupBoxDeductions.SetBounds(480, 10, 460, 180);

            this.lblSSS = new System.Windows.Forms.Label();
            this.lblSSS.Text = "SSS:";
            this.lblSSS.SetBounds(10, 25, 80, 20);
            this.txtSSS = new System.Windows.Forms.TextBox();
            this.txtSSS.SetBounds(100, 22, 120, 22);

            this.lblPhilHealth = new System.Windows.Forms.Label();
            this.lblPhilHealth.Text = "PhilHealth:";
            this.lblPhilHealth.SetBounds(10, 55, 80, 20);
            this.txtPhilHealth = new System.Windows.Forms.TextBox();
            this.txtPhilHealth.SetBounds(100, 52, 120, 22);

            this.lblPagIbig = new System.Windows.Forms.Label();
            this.lblPagIbig.Text = "Pag-IBIG:";
            this.lblPagIbig.SetBounds(10, 85, 80, 20);
            this.txtPagIbig = new System.Windows.Forms.TextBox();
            this.txtPagIbig.SetBounds(100, 82, 120, 22);

            this.lblIncomeTax = new System.Windows.Forms.Label();
            this.lblIncomeTax.Text = "Income Tax:";
            this.lblIncomeTax.SetBounds(10, 115, 80, 20);
            this.txtIncomeTax = new System.Windows.Forms.TextBox();
            this.txtIncomeTax.SetBounds(100, 112, 120, 22);

            this.groupBoxDeductions.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSSS, this.txtSSS,
                this.lblPhilHealth, this.txtPhilHealth,
                this.lblPagIbig, this.txtPagIbig,
                this.lblIncomeTax, this.txtIncomeTax
            });

            // Other Deductions
            this.groupBoxOtherDeds = new System.Windows.Forms.GroupBox();
            this.groupBoxOtherDeds.Text = "Other Deductions (Loans)";
            this.groupBoxOtherDeds.SetBounds(480, 200, 460, 140);

            this.lblLoanSSS = new System.Windows.Forms.Label();
            this.lblLoanSSS.Text = "SSS Loan:";
            this.lblLoanSSS.SetBounds(10, 25, 80, 20);
            this.txtLoanSSS = new System.Windows.Forms.TextBox();
            this.txtLoanSSS.SetBounds(100, 22, 120, 22);

            this.lblLoanPagIbig = new System.Windows.Forms.Label();
            this.lblLoanPagIbig.Text = "Pag-IBIG Loan:";
            this.lblLoanPagIbig.SetBounds(10, 55, 80, 20);
            this.txtLoanPagIbig = new System.Windows.Forms.TextBox();
            this.txtLoanPagIbig.SetBounds(100, 52, 120, 22);

            this.lblLoanSalary = new System.Windows.Forms.Label();
            this.lblLoanSalary.Text = "Salary Loan:";
            this.lblLoanSalary.SetBounds(240, 25, 80, 20);
            this.txtLoanSalary = new System.Windows.Forms.TextBox();
            this.txtLoanSalary.SetBounds(330, 22, 120, 22);

            this.lblLoanOther = new System.Windows.Forms.Label();
            this.lblLoanOther.Text = "Other Loan:";
            this.lblLoanOther.SetBounds(240, 55, 80, 20);
            this.txtLoanOther = new System.Windows.Forms.TextBox();
            this.txtLoanOther.SetBounds(330, 52, 120, 22);

            this.groupBoxOtherDeds.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblLoanSSS, this.txtLoanSSS,
                this.lblLoanPagIbig, this.txtLoanPagIbig,
                this.lblLoanSalary, this.txtLoanSalary,
                this.lblLoanOther, this.txtLoanOther
            });

            // Summary
            this.groupBoxSummary = new System.Windows.Forms.GroupBox();
            this.groupBoxSummary.Text = "Summary";
            this.groupBoxSummary.SetBounds(10, 330, 460, 140);

            this.lblGross = new System.Windows.Forms.Label();
            this.lblGross.Text = "Gross Income:";
            this.lblGross.SetBounds(10, 25, 100, 20);
            this.txtGross = new System.Windows.Forms.TextBox();
            this.txtGross.SetBounds(120, 22, 120, 22);
            this.txtGross.ReadOnly = true;

            this.lblTotalDeductions = new System.Windows.Forms.Label();
            this.lblTotalDeductions.Text = "Total Deductions:";
            this.lblTotalDeductions.SetBounds(10, 55, 110, 20);
            this.txtTotalDeductions = new System.Windows.Forms.TextBox();
            this.txtTotalDeductions.SetBounds(120, 52, 120, 22);
            this.txtTotalDeductions.ReadOnly = true;

            this.lblNet = new System.Windows.Forms.Label();
            this.lblNet.Text = "Net Income:";
            this.lblNet.SetBounds(10, 85, 100, 20);
            this.txtNet = new System.Windows.Forms.TextBox();
            this.txtNet.SetBounds(120, 82, 120, 22);
            this.txtNet.ReadOnly = true;

            this.groupBoxSummary.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblGross, this.txtGross,
                this.lblTotalDeductions, this.txtTotalDeductions,
                this.lblNet, this.txtNet
            });

            // Buttons
            this.btnGross = new System.Windows.Forms.Button();
            this.btnGross.Text = "GROSS INCOME";
            this.btnGross.SetBounds(480, 360, 140, 30);
            this.btnGross.Click += new System.EventHandler(this.btnGross_Click);

            this.btnNet = new System.Windows.Forms.Button();
            this.btnNet.Text = "NET INCOME";
            this.btnNet.SetBounds(630, 360, 140, 30);
            this.btnNet.Click += new System.EventHandler(this.btnNet_Click);

            this.btnSave = new System.Windows.Forms.Button();
            this.btnSave.Text = "SAVE";
            this.btnSave.SetBounds(480, 400, 90, 30);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.SetBounds(580, 400, 90, 30);

            this.btnNew = new System.Windows.Forms.Button();
            this.btnNew.Text = "NEW";
            this.btnNew.SetBounds(680, 400, 90, 30);
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);

            // Add controls to form
            this.Controls.Add(this.groupBoxEmployee);
            this.Controls.Add(this.groupBoxIncome);
            this.Controls.Add(this.groupBoxDeductions);
            this.Controls.Add(this.groupBoxOtherDeds);
            this.Controls.Add(this.groupBoxSummary);
            this.Controls.Add(this.btnGross);
            this.Controls.Add(this.btnNet);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnNew);
        }

        #endregion
    }
}

