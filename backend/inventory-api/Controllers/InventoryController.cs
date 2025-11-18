using inventory_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace inventory_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly string connectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;";

        [HttpPost]
        public ActionResult SaveInventory(inventory inventorydto)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_SaveInventory", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ProductId", inventorydto.ProductId);
                command.Parameters.AddWithValue("@ProductName", inventorydto.ProductName ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@StockAvailable", inventorydto.StockAvailable);
                command.Parameters.AddWithValue("@Reorderstock", inventorydto.Reorderstock);

                connection.Open();
                command.ExecuteNonQuery();
            }

            return Ok("Inventory saved successfully.");
        }

        [HttpGet]
        public ActionResult GetInventoryData()
        {
            List<inventory> response = new List<inventory>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_getinventorydata", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        inventory item = new inventory
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            ProductName = Convert.ToString(reader["ProductName"]),
                            StockAvailable = Convert.ToInt32(reader["StockAvailable"]),
                            Reorderstock = Convert.ToInt32(reader["Reorderstock"])
                        };
                        response.Add(item);
                    }
                }
            }

            return Ok(JsonConvert.SerializeObject(response));
        }
        [HttpDelete]
        public ActionResult Deleteinventorydetails(int ProductId)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;"
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_Deleteinventorydetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            command.Parameters.AddWithValue("@ProductId", ProductId);
            command.ExecuteNonQuery();
            connection.Close();
            return Ok("Inventory details deleted successfully.");   

        }
        [HttpPut]
        public ActionResult updateinventorydetails(inventory inventorydto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;"
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_updateinventorydetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            command.Parameters.AddWithValue("@ProductId", inventorydto.ProductId);
            command.Parameters.AddWithValue("@ProductName", inventorydto.ProductName ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@StockAvailable", inventorydto.StockAvailable);
            command.Parameters.AddWithValue("@Reorderstock", inventorydto.Reorderstock);
            command.ExecuteNonQuery();
            connection.Close(); 
            return Ok("Inventory details updated successfully.");
        }



        }
    }
