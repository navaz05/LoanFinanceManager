using System;
using System.Data;
using System.Data.SqlClient;

namespace LoanFinanceManager.DAL
{
    public class PaymentsDAL
    {
        public int InsertPayment(int loanId, DateTime paymentDate, decimal amountPaid)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "INSERT INTO Payments (LoanID, PaymentDate, AmountPaid) VALUES (@LoanID, @Date, @Amount)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@LoanID", loanId);
                    cmd.Parameters.AddWithValue("@Date", paymentDate);
                    cmd.Parameters.AddWithValue("@Amount", amountPaid);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetPaymentsForLoan(int loanId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT PaymentID, PaymentDate, AmountPaid FROM Payments WHERE LoanID = @LoanID ORDER BY PaymentDate DESC";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@LoanID", loanId);
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public decimal GetDailyPaymentTotal(DateTime date)
        {
            decimal total = 0;
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT SUM(AmountPaid) FROM Payments WHERE PaymentDate = @Date";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Date", date.Date);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value) { total = Convert.ToDecimal(result); }
                }
            }
            return total;
        }
    }
}