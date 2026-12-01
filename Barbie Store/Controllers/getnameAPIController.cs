
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using Barbie_Store.Models;

namespace Barbie_Store.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class getnameAPIController : ControllerBase
    {
        [HttpGet("{role}")]
        public IEnumerable<myname> Get(string role)
        {
            List<myname> li = new List<myname>();

            var builder = WebApplication.CreateBuilder();
            string conStr = builder.Configuration.GetConnectionString("Barbie_StoreContext");

            SqlConnection conn1 = new SqlConnection(conStr);

            string sql;
            sql = "SELECT * FROM usersaccounts where role ='" + role + "' ";

            SqlCommand comm = new SqlCommand(sql, conn1);
            conn1.Open();

            SqlDataReader reader = comm.ExecuteReader();

            while (reader.Read())
            {
                li.Add(new myname
                {
                    name = (string)reader["name"],
                });
            }

            reader.Close();
            conn1.Close();

            return li;
        }
    }
}
