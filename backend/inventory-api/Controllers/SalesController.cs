using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using inventory_api.Models;
using Newtonsoft.Json;

namespace inventory_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly string connectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;";

        // ✅ GET: Get all Sale records
        [HttpGet]
        public ActionResult GetSaleData()
        {
            var response = new List<object>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SP_GetSale", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new
                        {
                            SaleId = Convert.ToInt32(reader["SaleId"]),
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                            CustomerId = Convert.ToInt32(reader["CustomerId"]),
                            SaleDate = Convert.ToDateTime(reader["SaleDate"])
                        };
                        response.Add(item);
                    }
                }
            }

            return Ok(JsonConvert.SerializeObject(response));
        }

        // ✅ POST: Add new Sale
        [HttpPost]
        public IActionResult AddSale([FromBody] Sale sale)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SP_AddSale", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductId", sale.ProductId);
                    command.Parameters.AddWithValue("@Quantity", sale.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", sale.UnitPrice);
                    command.Parameters.AddWithValue("@CustomerId", sale.CustomerId);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                return Ok("✅ Sale added successfully and inventory updated.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error adding sale.", error = ex.Message });
            }
        }
    }
}
