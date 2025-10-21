using LoanFinanceManager.BLL;
using LoanFinanceManager.DAL;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LoanFinanceManager
{
    public partial class LoanTypesForm : Form
    {
        int loanTypeId = 0;

        public LoanTypesForm()
        {
            InitializeComponent();
        }

        private void LoanTypesForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadLoanTypesGrid();
        }

        private void StyleDataGridView()
        {
            dgvLoanTypes.BorderStyle = BorderStyle.None;
            dgvLoanTypes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255); // AliceBlue
            dgvLoanTypes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLoanTypes.DefaultCellStyle.SelectionBackColor = Color.Goldenrod;
            dgvLoanTypes.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvLoanTypes.BackgroundColor = Color.White;
            dgvLoanTypes.EnableHeadersVisualStyles = false;
            dgvLoanTypes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvLoanTypes.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvLoanTypes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoanTypes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadLoanTypesGrid()
        {
            LoanTypesDAL dal = new LoanTypesDAL();
            dgvLoanTypes.DataSource = dal.GetAllLoanTypes();
        }

        private void ClearControls()
        {
            txtName.Text = "";
            numInterestRate.Value = 0;
            txtDescription.Text = "";
            loanTypeId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LoanTypesBLL bll = new LoanTypesBLL();
            bool isSuccess = bll.SaveLoanType(txtName.Text, numInterestRate.Value, txtDescription.Text);
            if (isSuccess)
            {
                MessageBox.Show("Loan Type saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLoanTypesGrid();
                ClearControls();
            }
            else { MessageBox.Show("Failed to save Loan Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            LoanTypesBLL bll = new LoanTypesBLL();
            bool isSuccess = bll.UpdateLoanType(loanTypeId, txtName.Text, numInterestRate.Value, txtDescription.Text);
            if (isSuccess)
            {
                MessageBox.Show("Loan Type updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLoanTypesGrid();
                ClearControls();
            }
            else { MessageBox.Show("Failed to update. Make sure a Loan Type is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Are you sure? Deleting a Loan Type can cause issues if it's already in use.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                LoanTypesBLL bll = new LoanTypesBLL();
                bool isSuccess = bll.DeleteLoanType(loanTypeId);
                if (isSuccess)
                {
                    MessageBox.Show("Loan Type deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLoanTypesGrid();
                    ClearControls();
                }
                else { MessageBox.Show("Failed to delete. Make sure a Loan Type is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void dgvLoanTypes_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoanTypes.Rows[e.RowIndex];
                loanTypeId = Convert.ToInt32(row.Cells["LoanTypeID"].Value);
                txtName.Text = row.Cells["TypeName"].Value.ToString();
                numInterestRate.Value = Convert.ToDecimal(row.Cells["InterestRate"].Value);
                txtDescription.Text = row.Cells["Description"].Value.ToString();
            }
        }
    }
}