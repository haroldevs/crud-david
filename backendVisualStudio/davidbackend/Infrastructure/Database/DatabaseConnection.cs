using Microsoft.Extensions.Configuration;
using System.Data;

namespace Infrastructure.Database
{
    public class DatabaseConnection(IConfiguration configuration)
    {
        public IDbConnection GetConnection()
        {
            var conn = configuration.GetConnectionString("DefaultConnection");
            return new Npgsql.NpgsqlConnection(conn);
        }
    }
}
