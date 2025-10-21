using LoanFinanceManager.BLL;
using LoanFinanceManager.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LoanFinanceManager
{
    public partial class PaymentsForm : Form
    {
        public PaymentsForm()
        {
            InitializeComponent();
        }

        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadActiveLoansComboBox();
        }

        private void StyleDataGridView()
        {
            dgvPayments.BorderStyle = BorderStyle.None;
            dgvPayments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvPayments.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPayments.DefaultCellStyle.SelectionBackColor = Color.Goldenrod;
            dgvPayments.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvPayments.BackgroundColor = Color.White;
            dgvPayments.EnableHeadersVisualStyles = false;
            dgvPayments.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPayments.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvPayments.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPayments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadActiveLoansComboBox()
        {
            LoansDAL dal = new LoansDAL();
            cmbLoans.DataSource = dal.GetActiveLoansForComboBox();
            cmbLoans.DisplayMember = "DisplayText";
            cmbLoans.ValueMember = "LoanID";
            cmbLoans.SelectedIndex = -1; // Start with no selection
        }

        private void cmbLoans_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check SelectedItem instead of SelectedValue for better reliability
            if (cmbLoans.SelectedItem == null) return;

            // THE FIX IS HERE: Get the LoanID from the selected DataRowView
            int loanId = Convert.ToInt32(((DataRowView)cmbLoans.SelectedItem)["LoanID"]);

            // Get and display loan details
            LoansDAL loansDal = new LoansDAL();
            DataRow loanDetails = loansDal.GetLoanDetailsById(loanId);
            if (loanDetails != null)
            {
                txtClientName.Text = loanDetails["ClientName"].ToString();
                txtLoanAmount.Text = Convert.ToDecimal(loanDetails["PrincipalAmount"]).ToString("N2");
                txtEMI.Text = Convert.ToDecimal(loanDetails["MonthlyInstallment"]).ToString("0.00");
                numAmountPaid.Value = Convert.ToDecimal(loanDetails["MonthlyInstallment"]);
            }

            // Get and display payment history for this loan
            LoadPaymentHistory(loanId);
        }

        private void LoadPaymentHistory(int loanId)
        {
            PaymentsDAL paymentsDal = new PaymentsDAL();
            dgvPayments.DataSource = paymentsDal.GetPaymentsForLoan(loanId);
        }

        private void btnSavePayment_Click(object sender, EventArgs e)
        {
            if (cmbLoans.SelectedValue == null)
            {
                MessageBox.Show("Please select a loan first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int loanId = Convert.ToInt32(cmbLoans.SelectedValue);
            DateTime paymentDate = dtpPaymentDate.Value;
            decimal amountPaid = numAmountPaid.Value;

            PaymentsBLL bll = new PaymentsBLL();
            bool isSuccess = bll.SavePayment(loanId, paymentDate, amountPaid);

            if (isSuccess)
            {
                MessageBox.Show("Payment saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPaymentHistory(loanId); // Refresh the payment history grid
            }
            else
            {
                MessageBox.Show("Failed to save payment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}