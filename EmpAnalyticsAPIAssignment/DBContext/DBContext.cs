using Microsoft.Data.SqlClient;
using System.Data;

namespace EmpAnalyticsAPIAssignment.DBContext
{
    public class DBContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionsting;

        public DBContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionsting = _configuration.GetConnectionString("Dbconnection");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connectionsting);
    }
}

