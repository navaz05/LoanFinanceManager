using System;
using System.Data;
using System.Data.SqlClient;

namespace LoanFinanceManager.DAL
{
    public class LoansDAL
    {
        // Method to insert a new loan into the database
        public int InsertLoan(int clientId, int loanTypeId, decimal principal, decimal interestRate, int term, decimal emi, DateTime disbursementDate, string status)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = @"INSERT INTO Loans 
                               (ClientID, LoanTypeID, PrincipalAmount, InterestRate, TermInMonths, MonthlyInstallment, DisbursementDate, Status) 
                               VALUES 
                               (@ClientID, @LoanTypeID, @Principal, @Interest, @Term, @EMI, @Date, @Status)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);
                    cmd.Parameters.AddWithValue("@LoanTypeID", loanTypeId);
                    cmd.Parameters.AddWithValue("@Principal", principal);
                    cmd.Parameters.AddWithValue("@Interest", interestRate);
                    cmd.Parameters.AddWithValue("@Term", term);
                    cmd.Parameters.AddWithValue("@EMI", emi);
                    cmd.Parameters.AddWithValue("@Date", disbursementDate);
                    cmd.Parameters.AddWithValue("@Status", status);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Method to get all loans for the grid view
        public DataTable GetAllLoans()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = @"SELECT 
                                 l.LoanID, c.ClientName, lt.TypeName as 'LoanType', 
                                 l.PrincipalAmount, l.MonthlyInstallment, l.TermInMonths, l.DisbursementDate, l.Status 
                                 FROM Loans l
                                 JOIN Clients c ON l.ClientID = c.ClientID
                                 JOIN LoanTypes lt ON l.LoanTypeID = lt.LoanTypeID
                                 ORDER BY l.DisbursementDate DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Method for the dashboard to get total loan amount disbursed
        public decimal GetTotalLoanAmount()
        {
            decimal total = 0;
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT SUM(PrincipalAmount) FROM Loans";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value) { total = (decimal)result; }
                }
            }
            return total;
        }

        // In LoanFinanceManager/DAL/LoansDAL.cs
        // ... (existing methods are unchanged)

        // NEW METHOD: Gets all active loans for dropdown lists
        public DataTable GetActiveLoansForComboBox()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = @"SELECT l.LoanID, c.ClientName + ' | Loan #' + CONVERT(varchar, l.LoanID) as DisplayText 
                         FROM Loans l 
                         JOIN Clients c ON l.ClientID = c.ClientID 
                         WHERE l.Status = 'Active'";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // NEW METHOD: Gets all details for a single loan
        public DataRow GetLoanDetailsById(int loanId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = @"SELECT 
                         c.ClientName, l.PrincipalAmount, l.MonthlyInstallment, l.DisbursementDate 
                         FROM Loans l
                         JOIN Clients c ON l.ClientID = c.ClientID
                         WHERE l.LoanID = @LoanID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@LoanID", loanId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            // Return the first row if it exists
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
        // In LoanFinanceManager/DAL/LoansDAL.cs
        // REPLACE the GetActiveLoansForComboBox method with this one:

        public DataTable GetAllLoansForComboBox()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                // Removed the "WHERE l.Status = 'Active'" to get all loans
                string query = @"SELECT l.LoanID, c.ClientName + ' | Loan #' + CONVERT(varchar, l.LoanID) as DisplayText 
                         FROM Loans l 
                         JOIN Clients c ON l.ClientID = c.ClientID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}