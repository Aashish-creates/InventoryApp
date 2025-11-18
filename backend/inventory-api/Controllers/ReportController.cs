using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Newtonsoft.Json;

namespace inventory_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly string connectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;";

        [HttpGet("customer/{customerId}")]
        public IActionResult GetCustomerFullDetails(int customerId)
        {
            var response = new List<object>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetCustomerFullDetails", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CustomerId", customerId);

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        response.Add(new
                        {
                            CustomerId = reader["customerid"],
                            CustomerName = reader["CustomerName"],
                            CustomerEmail = reader["CustomerEmail"],
                            CustomerPhone = reader["CustomerPhone"],
                            BillId = reader["BillId"],
                            BillTotal = reader["BillTotal"],
                            BillDate = reader["BillDate"],
                            SaleId = reader["SaleId"],
                            SoldProductId = reader["SoldProductId"],
                            ProductSold = reader["ProductSold"],
                            SoldQuantity = reader["SoldQuantity"],
                            SoldPrice = reader["SoldPrice"],
                            SaleDate = reader["SaleDate"],
                            SupplierName = reader["SupplierName"],
                            PurchasedQty = reader["PurchasedQty"],
                            PurchasePrice = reader["PurchasePrice"],
                            PurchaseDate = reader["PurchaseDate"],
                            StockAvailable = reader["StockAvailable"]
                        });
                    }
                }
            }

            return Ok(response);
        }
    }
}
