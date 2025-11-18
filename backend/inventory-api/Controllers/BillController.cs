using inventory_api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Newtonsoft.Json;

namespace inventory_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
        private readonly string connectionString =
            "Server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;";

        // ✅ 1️⃣ POST: Save Bill
        [HttpPost]
        public ActionResult SaveBillDetails([FromBody] Bill billdto)
        {
            if (billdto == null)
                return BadRequest("Bill data missing.");
            if (billdto.CustomerId <= 0)
                return BadRequest("Invalid CustomerId.");
            if (billdto.TotalAmount <= 0)
                return BadRequest("Invalid TotalAmount.");

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_SaveBillDetails", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@CustomerId", billdto.CustomerId);
                command.Parameters.AddWithValue("@TotalAmount", billdto.TotalAmount);
                command.Parameters.AddWithValue("@BillDate", billdto.BillDate);

                connection.Open();
                command.ExecuteNonQuery();
            }

            return Ok("✅ Bill added successfully.");
        }

        // ✅ 2️⃣ GET: Get all Bills
        [HttpGet]
        public ActionResult GetBillDetails()
        {
            List<Bill> response = new List<Bill>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_GetBillDetails", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Bill item = new Bill
                        {
                            BillId = Convert.ToInt32(reader["BillId"]),
                            CustomerId = Convert.ToInt32(reader["CustomerId"]),
                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                            BillDate = Convert.ToDateTime(reader["BillDate"])
                        };
                        response.Add(item);
                    }
                }
            }

            return Ok(JsonConvert.SerializeObject(response));
        }

        // ✅ 3️⃣ DELETE: Delete Bill by ID
        [HttpDelete]
        public ActionResult DeleteBill(int BillId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_DeleteBillDetails", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BillId", BillId);

                connection.Open();
                command.ExecuteNonQuery();
            }

            return Ok("🗑️ Bill deleted successfully.");
        }

        // ✅ 4️⃣ GET: Get Total Amount by CustomerId
        [HttpGet("customer-total/{customerId}")]
        public IActionResult GetCustomerTotal(int customerId)
        {
            try
            {
                decimal totalAmount = 0;

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("sp_GetCustomerTotalAmount", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerId", customerId);

                    connection.Open();

                    var result = command.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        totalAmount = Convert.ToDecimal(result);
                    }
                }

                return Ok(new { CustomerId = customerId, TotalAmount = totalAmount });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error fetching total amount.", error = ex.Message });
            }
        }
    }
}
