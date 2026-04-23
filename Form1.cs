using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PayrollApplicationDevelopment
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Helper to parse decimal safely
        private decimal ParseDecimal(string s)
        {
            decimal v;
            if (decimal.TryParse(s, out v)) return v;
            return 0m;
        }

        // GROSS button: compute line items and gross income. Uses SSS lookup table implemented below.
        private void btnGross_Click(object sender, EventArgs e)
        {
            decimal rateBasic = ParseDecimal(txtRateBasic.Text);
            decimal hrsBasic = ParseDecimal(txtHrsBasic.Text);
            decimal rateHonor = ParseDecimal(txtRateHonor.Text);
            decimal hrsHonor = ParseDecimal(txtHrsHonor.Text);
            decimal rateOther = ParseDecimal(txtRateOther.Text);
            decimal hrsOther = ParseDecimal(txtHrsOther.Text);

            decimal basicIncome = rateBasic * hrsBasic;
            decimal honorIncome = rateHonor * hrsHonor;
            decimal otherIncome = rateOther * hrsOther;

            decimal gross = basicIncome + honorIncome + otherIncome;

            txtGross.Text = gross.ToString("F2");

            // Pag-IBIG fixed
            txtPagIbig.Text = "200.00";

            // SSS lookup
            decimal sss = LookupSSSContribution(gross);
            txtSSS.Text = sss.ToString("F2");

            // PhilHealth and IncomeTax placeholders (0 until tables provided)
            txtPhilHealth.Text = "0.00";
            txtIncomeTax.Text = "0.00";
        }

        // NET button: sum deductions and compute net income
        private void btnNet_Click(object sender, EventArgs e)
        {
            decimal gross = ParseDecimal(txtGross.Text);
            decimal sss = ParseDecimal(txtSSS.Text);
            decimal ph = ParseDecimal(txtPhilHealth.Text);
            decimal pagibig = ParseDecimal(txtPagIbig.Text);
            decimal itax = ParseDecimal(txtIncomeTax.Text);

            decimal loanSSS = ParseDecimal(txtLoanSSS.Text);
            decimal loanPag = ParseDecimal(txtLoanPagIbig.Text);
            decimal loanSalary = ParseDecimal(txtLoanSalary.Text);
            decimal loanOther = ParseDecimal(txtLoanOther.Text);

            decimal totalDeductions = sss + ph + pagibig + itax + loanSSS + loanPag + loanSalary + loanOther;
            txtTotalDeductions.Text = totalDeductions.ToString("F2");

            decimal net = gross - totalDeductions;
            txtNet.Text = net.ToString("F2");
        }

        // NEW button: clear all textboxes
        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                ClearControls(c);
            }
        }

        private void ClearControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Text = string.Empty;
                }
                else
                {
                    ClearControls(c);
                }
            }
        }

        // SAVE button: generate a simple payslip messagebox mapping some fixed labels
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Simple payslip summary
            string payslip = "Company: Lyceum of the Philippines University Cavite\r\n" +
                $"Employee: {txtName.Text} ({txtEmpNo.Text})\r\n" +
                $"Department: {txtDept.Text}    Designation: {txtDesig.Text}\r\n\r\n" +
                $"Gross Income: {txtGross.Text}\r\n" +
                $"SSS WISP: 750.00\r\n" +
                $"SSS: {txtSSS.Text}\r\n" +
                $"PhilHealth: {txtPhilHealth.Text}\r\n" +
                $"Pag-IBIG: {txtPagIbig.Text}\r\n" +
                $"Income Tax: {txtIncomeTax.Text}\r\n" +
                $"Total Deductions: {txtTotalDeductions.Text}\r\n\r\n" +
                $"Net Income: {txtNet.Text}\r\n";

            MessageBox.Show(payslip, "Payslip");
        }

        // Transcribed SSS lookup: simplified mapping from gross to employee contribution (total employee share)
        // This is a small transcription of the provided table focusing on ranges. For any gross above the highest bracket, use the max contribution.
        private decimal LookupSSSContribution(decimal gross)
        {
            // The SSS table provided maps ranges to an employee contribution column "Employee Total".
            // We'll implement a set of ranges from the image. This is not exhaustive but covers typical ranges up to 35,000.
            // If more precision is needed, further transcription can be added.

            var table = new List<Tuple<decimal, decimal, decimal>>(){
                // from, to, employee total
                Tuple.Create(0m, 5250m, 250m),
                Tuple.Create(5250.01m, 5750m, 275m),
                Tuple.Create(5750.01m, 6250m, 300m),
                Tuple.Create(6250.01m, 6750m, 325m),
                Tuple.Create(6750.01m, 7250m, 350m),
                Tuple.Create(7250.01m, 7750m, 375m),
                Tuple.Create(7750.01m, 8250m, 400m),
                Tuple.Create(8250.01m, 8750m, 425m),
                Tuple.Create(8750.01m, 9250m, 450m),
                Tuple.Create(9250.01m, 9750m, 475m),
                Tuple.Create(9750.01m, 10250m, 500m),
                Tuple.Create(10250.01m, 10750m, 525m),
                Tuple.Create(10750.01m, 11250m, 550m),
                Tuple.Create(11250.01m, 11750m, 575m),
                Tuple.Create(11750.01m, 12250m, 600m),
                Tuple.Create(12250.01m, 12750m, 625m),
                Tuple.Create(12750.01m, 13250m, 650m),
                Tuple.Create(13250.01m, 13750m, 675m),
                Tuple.Create(13750.01m, 14250m, 700m),
                Tuple.Create(14250.01m, 14750m, 725m),
                Tuple.Create(14750.01m, 15250m, 750m),
                Tuple.Create(15250.01m, 15750m, 775m),
                Tuple.Create(15750.01m, 16250m, 800m),
                Tuple.Create(16250.01m, 16750m, 825m),
                Tuple.Create(16750.01m, 17250m, 850m),
                Tuple.Create(17250.01m, 17750m, 875m),
                Tuple.Create(17750.01m, 18250m, 900m),
                Tuple.Create(18250.01m, 18750m, 925m),
                Tuple.Create(18750.01m, 19250m, 950m),
                Tuple.Create(19250.01m, 19750m, 975m),
                Tuple.Create(19750.01m, 20250m, 1000m),
                Tuple.Create(20250.01m, 20750m, 1025m),
                Tuple.Create(20750.01m, 21250m, 1050m),
                Tuple.Create(21250.01m, 21750m, 1075m),
                Tuple.Create(21750.01m, 22250m, 1100m),
                Tuple.Create(22250.01m, 22750m, 1125m),
                Tuple.Create(22750.01m, 23250m, 1150m),
                Tuple.Create(23250.01m, 23750m, 1175m),
                Tuple.Create(23750.01m, 24250m, 1200m),
                Tuple.Create(24250.01m, 24750m, 1225m),
                Tuple.Create(24750.01m, 25250m, 1250m),
                Tuple.Create(25250.01m, 25750m, 1275m),
                Tuple.Create(25750.01m, 26250m, 1300m),
                Tuple.Create(26250.01m, 26750m, 1325m),
                Tuple.Create(26750.01m, 27250m, 1350m),
                Tuple.Create(27250.01m, 27750m, 1375m),
                Tuple.Create(27750.01m, 28250m, 1400m),
                Tuple.Create(28250.01m, 28750m, 1425m),
                Tuple.Create(28750.01m, 29250m, 1450m),
                Tuple.Create(29250.01m, 29750m, 1475m),
                Tuple.Create(29750.01m, 30250m, 1500m),
                Tuple.Create(30250.01m, 30750m, 1525m),
                Tuple.Create(30750.01m, 31250m, 1550m),
                Tuple.Create(31250.01m, 31750m, 1575m),
                Tuple.Create(31750.01m, 32250m, 1600m),
                Tuple.Create(32250.01m, 32750m, 1625m),
                Tuple.Create(32750.01m, 33250m, 1650m),
                Tuple.Create(33250.01m, 33750m, 1675m),
                Tuple.Create(33750.01m, 34250m, 1700m),
                Tuple.Create(34250.01m, 34750m, 1725m),
                Tuple.Create(34750.01m, 99999999m, 1750m)
            };

            foreach (var row in table)
            {
                if (gross >= row.Item1 && gross <= row.Item2) return row.Item3;
            }

            return 0m;
        }
    }
}
