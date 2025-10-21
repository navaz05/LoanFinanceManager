using LoanFinanceManager;
using System;
using System.Windows.Forms;

namespace FinanceLoanManagementSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new DashboardForm()); // Change this line
        }
    }
}