using LoanFinanceManager.DAL;
using System;

namespace LoanFinanceManager.BLL
{
    public class LoansBLL
    {
        // EMI Calculation Logic
        // Formula: E = P * r * (1+r)^n / ((1+r)^n - 1)
        public static decimal CalculateEMI(decimal principal, decimal annualRate, int termInMonths)
        {
            if (termInMonths <= 0) return 0;

            // Convert annual rate to monthly rate
            double monthlyRate = (double)(annualRate / 12 / 100);
            double P = (double)principal;
            int n = termInMonths;

            // Handle case where interest rate is 0
            if (monthlyRate == 0) return principal / termInMonths;

            double emi = P * monthlyRate * (Math.Pow(1 + monthlyRate, n)) / (Math.Pow(1 + monthlyRate, n) - 1);

            return (decimal)emi;
        }

        public bool SaveLoan(int clientId, int loanTypeId, decimal principal, decimal interestRate, int term, decimal emi, DateTime disbursementDate, string status)
        {
            // Business Rule validation
            if (clientId == 0 || loanTypeId == 0 || principal <= 0 || term <= 0 || emi <= 0)
            {
                return false;
            }

            LoansDAL dal = new LoansDAL();
            int result = dal.InsertLoan(clientId, loanTypeId, principal, interestRate, term, emi, disbursementDate, status);
            return result > 0;
        }

        public decimal GetTotalLoanAmount()
        {
            LoansDAL dal = new LoansDAL();
            return dal.GetTotalLoanAmount();
        }
    }
}