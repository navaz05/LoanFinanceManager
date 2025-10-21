using LoanFinanceManager.DAL;
using System.Data;
using System.Data.SqlClient;

namespace FinanceLoanManagementSystem.DAL
{
    public class ClientsDAL
    {
        // Method to retrieve all active clients from the database
        public DataTable GetAllClients()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT ClientID, ClientName, Contact, Address FROM Clients WHERE IsActive = 1", con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        // Method to insert a new client into the database
        public int InsertClient(string name, string contact, string address)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "INSERT INTO Clients (ClientName, Contact, Address) VALUES (@Name, @Contact, @Address)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Contact", contact);
                    cmd.Parameters.AddWithValue("@Address", address);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Method to update an existing client's details
        public int UpdateClient(int clientId, string name, string contact, string address)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "UPDATE Clients SET ClientName = @Name, Contact = @Contact, Address = @Address WHERE ClientID = @ClientID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Contact", contact);
                    cmd.Parameters.AddWithValue("@Address", address);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Method to "soft delete" a client by marking them as inactive
        public int DeleteClient(int clientId)
        {
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "UPDATE Clients SET IsActive = 0 WHERE ClientID = @ClientID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@ClientID", clientId);
                    con.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetTotalClients()
        {
            int total = 0;
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                string query = "SELECT COUNT(*) FROM Clients WHERE IsActive = 1";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    // ExecuteScalar is used to get a single value from a query
                    total = (int)cmd.ExecuteScalar();
                }
            }
            return total;
        }

        public DataTable GetClientsForComboBox()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = SqlConfiguration.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT ClientID, ClientName FROM Clients WHERE IsActive = 1", con))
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