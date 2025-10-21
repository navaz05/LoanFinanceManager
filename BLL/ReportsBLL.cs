using LoanFinanceManager.DAL;
using System;
using System.Data;

namespace LoanFinanceManager.BLL
{
    public class ReportsBLL
    {
        public DataTable GenerateLoanStatement(int loanId)
        {
            // 1. Create the structure for our report DataTable
            DataTable statementDt = new DataTable();
            statementDt.Columns.Add("Date", typeof(DateTime));
            statementDt.Columns.Add("Description", typeof(string));
            statementDt.Columns.Add("Debit", typeof(decimal));
            statementDt.Columns.Add("Credit", typeof(decimal));
            statementDt.Columns.Add("Balance", typeof(decimal));

            // 2. Get the initial loan details
            LoansDAL loansDal = new LoansDAL();
            DataRow loanDetails = loansDal.GetLoanDetailsById(loanId);
            if (loanDetails == null)
            {
                return statementDt; // Return empty table if loan not found
            }
            decimal principalAmount = Convert.ToDecimal(loanDetails["PrincipalAmount"]);
            DateTime disbursementDate = Convert.ToDateTime(loanDetails["DisbursementDate"]);

            // 3. Add the first row for the loan disbursement
            decimal runningBalance = principalAmount;
            statementDt.Rows.Add(disbursementDate, "Loan Disbursed", principalAmount, 0, runningBalance);

            // 4. Get all payments for this loan
            PaymentsDAL paymentsDal = new PaymentsDAL();
            DataTable payments = paymentsDal.GetPaymentsForLoan(loanId);

            // 5. Loop through each payment and add it to the statement
            foreach (DataRow paymentRow in payments.Rows)
            {
                DateTime paymentDate = Convert.ToDateTime(paymentRow["PaymentDate"]);
                decimal amountPaid = Convert.ToDecimal(paymentRow["AmountPaid"]);
                runningBalance -= amountPaid; // Subtract payment from balance
                statementDt.Rows.Add(paymentDate, "Payment Received", 0, amountPaid, runningBalance);
            }

            return statementDt;
        }
    }
}