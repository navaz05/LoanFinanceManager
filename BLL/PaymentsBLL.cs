using LoanFinanceManager.DAL;
using System;

namespace LoanFinanceManager.BLL
{
    public class PaymentsBLL
    {
        public bool SavePayment(int loanId, DateTime paymentDate, decimal amountPaid)
        {
            if (loanId == 0 || amountPaid <= 0)
            {
                return false;
            }
            PaymentsDAL dal = new PaymentsDAL();
            int result = dal.InsertPayment(loanId, paymentDate, amountPaid);
            return result > 0;
        }

        public decimal GetDailyPaymentTotal(DateTime date)
        {
            PaymentsDAL dal = new PaymentsDAL();
            return dal.GetDailyPaymentTotal(date);
        }
    }
}