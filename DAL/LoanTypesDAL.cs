using System.Data;
using System.Data.SqlClient;

namespace LoanFinanceManager.DAL
{
    public class LoanTypesDAL
    {
        public DataTable GetAllLoanTypes()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM LoanTypes", con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int InsertLoanType(string name, decimal interestRate, string description)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "INSERT INTO LoanTypes (TypeName, InterestRate, Description) VALUES (@Name, @Rate, @Desc)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Rate", interestRate);
                    cmd.Parameters.AddWithValue("@Desc", description);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int UpdateLoanType(int loanTypeId, string name, decimal interestRate, string description)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "UPDATE LoanTypes SET TypeName = @Name, InterestRate = @Rate, Description = @Desc WHERE LoanTypeID = @LoanTypeID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@LoanTypeID", loanTypeId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Rate", interestRate);
                    cmd.Parameters.AddWithValue("@Desc", description);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int DeleteLoanType(int loanTypeId)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "DELETE FROM LoanTypes WHERE LoanTypeID = @LoanTypeID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@LoanTypeID", loanTypeId);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetTotalLoanTypes()
        {
            int total = 0;
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM LoanTypes";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }

        public DataTable GetLoanTypesForComboBox()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT LoanTypeID, TypeName, InterestRate FROM LoanTypes", con))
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