using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using inventory_api.Models;
using Newtonsoft.Json;

namespace inventory_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseController : ControllerBase
    {
        private readonly string connectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;";

        // ✅ GET: Get all Purchase records
        [HttpGet]
        public ActionResult GetPurchaseData()
        {
            var response = new List<object>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SP_GetPurchase", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new
                        {
                            PurchaseId = Convert.ToInt32(reader["PurchaseId"]),
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                            SupplierName = reader["SupplierName"].ToString(),
                            PurchaseDate = Convert.ToDateTime(reader["PurchaseDate"])
                        };
                        response.Add(item);
                    }
                }
            }

            return Ok(JsonConvert.SerializeObject(response));
        }

        // ✅ POST: Add new Purchase
        [HttpPost]
        public IActionResult AddPurchase([FromBody] Purchase purchase)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("SP_AddPurchase", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductId", purchase.ProductId);
                    command.Parameters.AddWithValue("@Quantity", purchase.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", purchase.UnitPrice);
                    command.Parameters.AddWithValue("@SupplierName", purchase.SupplierName ?? (object)DBNull.Value);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                return Ok("✅ Purchase added successfully and inventory updated.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error adding purchase.", error = ex.Message });
            }
        }
    }
}
