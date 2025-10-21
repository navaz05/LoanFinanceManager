using FinanceLoanManagementSystem.BLL;
using LoanFinanceManager.BLL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LoanFinanceManager
{
    public partial class DashboardForm : Form
    {
        public DashboardForm() { InitializeComponent(); }
        private void ActivateButton(Button senderBtn) { if (senderBtn == null) return; foreach (Control ctrl in panelMenu.Controls) { if (ctrl is Button) { ctrl.BackColor = Color.LightSteelBlue; } } senderBtn.BackColor = Color.FloralWhite; panelActiveIndicator.Height = senderBtn.Height; panelActiveIndicator.Top = senderBtn.Top; }
        private void LoadForm(Form frm) { panelMain.Controls.Clear(); frm.TopLevel = false; frm.FormBorderStyle = FormBorderStyle.None; frm.Dock = DockStyle.Fill; panelMain.Controls.Add(frm); frm.Show(); }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            btnDashboard_Click(btnDashboard, e);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ActivateButton(sender as Button);
            panelMain.Controls.Clear();
            panelMain.Controls.Add(flowLayoutPanelCards);

            ClientsBLL clientsBll = new ClientsBLL();
            lblClientCount.Text = clientsBll.GetTotalClients().ToString();

            LoanTypesBLL loanTypesBll = new LoanTypesBLL();
            lblLoanTypeCount.Text = loanTypesBll.GetTotalLoanTypes().ToString();

            LoansBLL loansBll = new LoansBLL();
            lblTotalLoanAmount.Text = "₹ " + loansBll.GetTotalLoanAmount().ToString("N2");

            // NEW: Load today's payment collections
            PaymentsBLL paymentsBll = new PaymentsBLL();
            lblTodaysCollection.Text = "₹ " + paymentsBll.GetDailyPaymentTotal(DateTime.Today).ToString("N2");
        }

        private void btnClients_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new ClientsForm()); }
        private void btnLoanTypes_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new LoanTypesForm()); }
        private void btnNewLoan_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new LoansForm()); }
        private void btnPayments_Click(object sender, EventArgs e) { ActivateButton(sender as Button); LoadForm(new PaymentsForm()); }

        // Add this one new method to your DashboardForm class
        private void btnReports_Click(object sender, EventArgs e)
        {
            ActivateButton(sender as Button);
            LoadForm(new LoanStatementForm());
        }
    }
}