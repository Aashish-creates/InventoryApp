using inventory_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data.SqlClient;

namespace inventory_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly string connectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;";

        [HttpPost]
        public ActionResult SaveCustomerData(Customer customerdto)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_SaveCustomerDetails", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                // ✅ Correct AddWithValue syntax
                command.Parameters.AddWithValue("@customerid", customerdto.customerid);
                command.Parameters.AddWithValue("@firstname", (object?)customerdto.firstname ?? DBNull.Value);
                command.Parameters.AddWithValue("@lastname", (object?)customerdto.lastname ?? DBNull.Value);
                command.Parameters.AddWithValue("@email", (object?)customerdto.email ?? DBNull.Value);
                command.Parameters.AddWithValue("@phone", (object?)customerdto.phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@registrationdate", (object?)customerdto.registrationdate ?? DBNull.Value);

                connection.Open();
                command.ExecuteNonQuery();
            }

            return Ok("Customer details saved successfully.");
        }

        [HttpGet]
        public ActionResult GetcustomerData()
        {
            List<customerdto> response = new List<customerdto>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("sp_getcustomerdetails", connection))
            {
                command.CommandType = System.Data.CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customerdto item = new customerdto
                        {
                            customerid = Convert.ToInt32(reader["customerid"]),
                            firstname = Convert.ToString(reader["firstname"]),
                            lastname = Convert.ToString(reader["lastname"]),
                            email = Convert.ToString(reader["email"]),
                            phone = Convert.ToString(reader["phone"]),
                            registrationdate = Convert.ToDateTime(reader["registrationdate"])
                        };
                        response.Add(item);
                    }
                }
            }

            return Ok(JsonConvert.SerializeObject(response));
        }
        [HttpDelete]
        public ActionResult Deletecustomerdetail(int customerid)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;"
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_deletecustomerdetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            command.Parameters.AddWithValue("@customerid", customerid);
            command.ExecuteNonQuery();
            connection.Close();
            return Ok("customer details deleted successfully.");
            

        }
        [HttpPut]
        public ActionResult updatecustomerdetails(Customer customerdto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "server=localhost\\SQLEXPRESS;Database=techdb;Trusted_Connection=True;MultipleActiveResultSets=true;"
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_UpdateCustomerDetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            command.Parameters.AddWithValue("@customerid", customerdto.customerid);
            command.Parameters.AddWithValue("@firstname", customerdto.firstname ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@lastname", customerdto.lastname ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@email", customerdto.email ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@phone", customerdto.phone);
            command.Parameters.AddWithValue("@registrationdate", customerdto.registrationdate);
            command.ExecuteNonQuery();
            connection.Close();
            return Ok("Customer details updated successfully.");
        }

    }
}
