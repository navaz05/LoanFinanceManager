using FinanceLoanManagementSystem.BLL;
using FinanceLoanManagementSystem.DAL;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace LoanFinanceManager // Using the namespace you requested
{
    public partial class ClientsForm : Form
    {
        int clientId = 0;

        public ClientsForm()
        {
            InitializeComponent();
        }

        private void ClientsForm_Load(object sender, EventArgs e)
        {
            StyleDataGridView();
            LoadClientsGrid();
        }

        private void StyleDataGridView()
        {
            dgvClients.BorderStyle = BorderStyle.None;
            dgvClients.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255); // AliceBlue
            dgvClients.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvClients.DefaultCellStyle.SelectionBackColor = Color.Goldenrod;
            dgvClients.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvClients.BackgroundColor = Color.White;
            dgvClients.EnableHeadersVisualStyles = false;
            dgvClients.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void LoadClientsGrid()
        {
            ClientsDAL clientsDal = new ClientsDAL();
            dgvClients.DataSource = clientsDal.GetAllClients();
        }

        private void ClearControls()
        {
            txtName.Text = "";
            txtContact.Text = "";
            txtAddress.Text = "";
            clientId = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ClientsBLL bll = new ClientsBLL();
            bool isSuccess = bll.SaveClient(txtName.Text, txtContact.Text, txtAddress.Text);

            if (isSuccess)
            {
                MessageBox.Show("Client saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClientsGrid();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to save client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            ClientsBLL bll = new ClientsBLL();
            bool isSuccess = bll.UpdateClient(clientId, txtName.Text, txtContact.Text, txtAddress.Text);

            if (isSuccess)
            {
                MessageBox.Show("Client updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClientsGrid();
                ClearControls();
            }
            else
            {
                MessageBox.Show("Failed to update client. Make sure a client is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this client?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                ClientsBLL bll = new ClientsBLL();
                bool isSuccess = bll.DeleteClient(clientId);
                if (isSuccess)
                {
                    MessageBox.Show("Client deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadClientsGrid();
                    ClearControls();
                }
                else
                {
                    MessageBox.Show("Failed to delete client. Make sure a client is selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearControls();
        }

        private void dgvClients_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClients.Rows[e.RowIndex];
                clientId = Convert.ToInt32(row.Cells[0].Value);
                txtName.Text = row.Cells[1].Value.ToString();
                txtContact.Text = row.Cells[2].Value.ToString();
                txtAddress.Text = row.Cells[3].Value.ToString();
            }
        }
    }
}