using System.Data.SqlClient;

namespace work031225.Models
{
    public class NorthwndDb
    {
        private string _connectionString;
        public NorthwndDb(string connectionString)
        {
            _connectionString = connectionString;
        }
        public List<Order> GetOrders() {
            var sqlconnection = new SqlConnection(_connectionString);
            var cmd = sqlconnection.CreateCommand();
            cmd.CommandText = "Select * from orders";
            sqlconnection.Open();
            var reader = cmd.ExecuteReader();
            List<Order> orders = new List<Order>();
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = (int)reader["OrderID"],
                    ShipName = (string)reader["ShipName"],
                });
            }
            return orders;
        }
    }
}
