using LoanFinanceManager.BLL;
using LoanFinanceManager.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LoanFinanceManager
{
    public partial class LoanStatementForm : Form
    {
        public LoanStatementForm()
        {
            InitializeComponent();
        }

        private void LoanStatementForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadLoansComboBox();
        }

        private void StyleDataGridView()
        {
            dgvReport.BorderStyle = BorderStyle.None;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.Goldenrod;
            dgvReport.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadLoansComboBox()
        {
            LoansDAL dal = new LoansDAL();
            cmbLoans.DataSource = dal.GetAllLoansForComboBox();
            cmbLoans.DisplayMember = "DisplayText";
            cmbLoans.ValueMember = "LoanID";
            cmbLoans.SelectedIndex = -1;
            cmbLoans.Text = "-- Select a Loan --";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbLoans.SelectedValue == null)
            {
                MessageBox.Show("Please select a loan to generate a statement.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int loanId = Convert.ToInt32(cmbLoans.SelectedValue);

            // Populate Header Info
            LoansDAL loansDal = new LoansDAL();
            DataRow loanDetails = loansDal.GetLoanDetailsById(loanId);
            if (loanDetails != null)
            {
                txtClientName.Text = loanDetails["ClientName"].ToString();
                txtLoanAmount.Text = "₹ " + Convert.ToDecimal(loanDetails["PrincipalAmount"]).ToString("N2");
            }

            // Generate and display statement
            ReportsBLL bll = new ReportsBLL();
            DataTable statement = bll.GenerateLoanStatement(loanId);
            dgvReport.DataSource = statement;

            // Display Final Balance
            if (statement.Rows.Count > 0)
            {
                txtFinalBalance.Text = "₹ " + Convert.ToDecimal(statement.Rows[statement.Rows.Count - 1]["Balance"]).ToString("N2");
            }
        }
    }
}