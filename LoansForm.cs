using FinanceLoanManagementSystem.DAL;
using LoanFinanceManager.BLL;
using LoanFinanceManager.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace LoanFinanceManager
{
    public partial class LoansForm : Form
    {
        public LoansForm()
        {
            InitializeComponent();
        }

        private void LoansForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadClientsComboBox();
            LoadLoanTypesComboBox();
            // Pre-fill Status ComboBox
            cmbStatus.Items.Add("Active");
            cmbStatus.Items.Add("Paid Off");
            cmbStatus.SelectedIndex = 0;

            LoadLoansGrid();
        }

        private void StyleDataGridView()
        {
            dgvLoans.BorderStyle = BorderStyle.None;
            dgvLoans.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            dgvLoans.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLoans.DefaultCellStyle.SelectionBackColor = Color.Goldenrod;
            dgvLoans.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvLoans.BackgroundColor = Color.White;
            dgvLoans.EnableHeadersVisualStyles = false;
            dgvLoans.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvLoans.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvLoans.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoans.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadClientsComboBox()
        {
            ClientsDAL dal = new ClientsDAL();
            cmbClients.DataSource = dal.GetClientsForComboBox();
            cmbClients.DisplayMember = "ClientName";
            cmbClients.ValueMember = "ClientID";
        }

        private void LoadLoanTypesComboBox()
        {
            LoanTypesDAL dal = new LoanTypesDAL();
            cmbLoanTypes.DataSource = dal.GetLoanTypesForComboBox();
            cmbLoanTypes.DisplayMember = "TypeName";
            cmbLoanTypes.ValueMember = "LoanTypeID";
        }

        private void LoadLoansGrid()
        {
            LoansDAL dal = new LoansDAL();
            dgvLoans.DataSource = dal.GetAllLoans();
        }

        private void cmbLoanTypes_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto-fill the interest rate when a loan type is selected
            if (cmbLoanTypes.SelectedItem != null)
            {
                DataRowView selectedLoanType = (DataRowView)cmbLoanTypes.SelectedItem;
                txtInterestRate.Text = selectedLoanType["InterestRate"].ToString();
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal principal = numPrincipal.Value;
            decimal rate = 0;
            Decimal.TryParse(txtInterestRate.Text, out rate);
            int term = (int)numTerm.Value;

            if (principal > 0 && rate > 0 && term > 0)
            {
                decimal emi = LoansBLL.CalculateEMI(principal, rate, term);
                txtEMI.Text = emi.ToString("0.00");
            }
            else
            {
                MessageBox.Show("Please ensure Principal, Rate, and Term are filled correctly.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Get values from controls
            int clientId = Convert.ToInt32(cmbClients.SelectedValue);
            int loanTypeId = Convert.ToInt32(cmbLoanTypes.SelectedValue);
            decimal principal = numPrincipal.Value;
            decimal interestRate = Convert.ToDecimal(txtInterestRate.Text);
            int term = (int)numTerm.Value;
            decimal emi = 0;
            Decimal.TryParse(txtEMI.Text, out emi);
            DateTime date = dtpDisbursementDate.Value;
            string status = cmbStatus.SelectedItem.ToString();

            // Validate EMI has been calculated
            if (emi == 0)
            {
                MessageBox.Show("Please calculate the EMI before saving.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Call BLL to save
            LoansBLL bll = new LoansBLL();
            bool isSuccess = bll.SaveLoan(clientId, loanTypeId, principal, interestRate, term, emi, date, status);

            if (isSuccess)
            {
                MessageBox.Show("Loan saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLoansGrid();
            }
            else
            {
                MessageBox.Show("Failed to save loan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}