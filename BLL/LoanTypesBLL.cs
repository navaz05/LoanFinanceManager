using LoanFinanceManager.DAL;

namespace LoanFinanceManager.BLL
{
    public class LoanTypesBLL
    {
        public bool SaveLoanType(string name, decimal interestRate, string description)
        {
            if (string.IsNullOrWhiteSpace(name) || interestRate <= 0)
            {
                return false;
            }
            LoanTypesDAL dal = new LoanTypesDAL();
            int result = dal.InsertLoanType(name, interestRate, description);
            return result > 0;
        }

        public bool UpdateLoanType(int loanTypeId, string name, decimal interestRate, string description)
        {
            if (loanTypeId == 0 || string.IsNullOrWhiteSpace(name) || interestRate <= 0)
            {
                return false;
            }
            LoanTypesDAL dal = new LoanTypesDAL();
            int result = dal.UpdateLoanType(loanTypeId, name, interestRate, description);
            return result > 0;
        }

        public bool DeleteLoanType(int loanTypeId)
        {
            if (loanTypeId == 0)
            {
                return false;
            }
            LoanTypesDAL dal = new LoanTypesDAL();
            int result = dal.DeleteLoanType(loanTypeId);
            return result > 0;
        }

        public int GetTotalLoanTypes()
        {
            LoanTypesDAL dal = new LoanTypesDAL();
            return dal.GetTotalLoanTypes();
        }
    }
}