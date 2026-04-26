using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace ASpynix.Web.Data
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;

        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Connection for Access Control & Child Startups Data
        public IDbConnection CreateCoreConnection()
            => new SqlConnection(_configuration.GetConnectionString("CoreConnection"));

        // Separate Connection for Error Handling & System Logs
        public IDbConnection CreateLogConnection()
            => new SqlConnection(_configuration.GetConnectionString("LogConnection"));
    }
}