using System.Data.SqlClient;

// Using the new namespace you specified
namespace LoanFinanceManager.DAL
{
    public class SqlConfiguration
    {
        // =======================================================================================
        // IMPORTANT: REPLACE "YOUR_SERVER_NAME" BELOW with your actual SQL Server name from SSMS.
        // =======================================================================================
        private static readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\navaz\Downloads\LoanFinanceManager-master\LoanFinanceManager-master\FinanceDB.mdf;Integrated Security=True";

        public static SqlConnection GetConnection()
        {
            // This method creates and returns a new connection object based on the string above.
            return new SqlConnection(connectionString);
        }
    }
}