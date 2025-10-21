using FinanceLoanManagementSystem.DAL;

namespace FinanceLoanManagementSystem.BLL
{
    public class ClientsBLL
    {
        // Method to save a new client
        public bool SaveClient(string name, string contact, string address)
        {
            // Business Rule: Client name cannot be empty.
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            ClientsDAL dal = new ClientsDAL();
            int result = dal.InsertClient(name, contact, address);
            return result > 0;
        }

        // Method to update a client
        public bool UpdateClient(int clientId, string name, string contact, string address)
        {
            // Business Rule: Client name cannot be empty and ID must be valid.
            if (string.IsNullOrWhiteSpace(name) || clientId == 0)
            {
                return false;
            }

            ClientsDAL dal = new ClientsDAL();
            int result = dal.UpdateClient(clientId, name, contact, address);
            return result > 0;
        }

        // Method to delete a client
        public bool DeleteClient(int clientId)
        {
            // Business Rule: ID must be valid.
            if (clientId == 0)
            {
                return false;
            }

            ClientsDAL dal = new ClientsDAL();
            int result = dal.DeleteClient(clientId);
            return result > 0;
        }

        public int GetTotalClients()
        {
            ClientsDAL dal = new ClientsDAL();
            return dal.GetTotalClients();
        }
    }
}