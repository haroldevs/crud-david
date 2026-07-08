using Dapper;
using Domain.Entities;
using Domain.IRepositories;
using Infrastructure.Database;

namespace Infrastructure.Repositories
{
    public class EmpleadoRepository(DatabaseConnection connection): IEmpleadoRepository
    {
        // codigo
        public async Task<List<EmpleadoEntity>> GetAll()
        {
            try
            {
                using var conn = connection.GetConnection();
                var sql = "SELECT * FROM empleado;";
                var result = await conn.QueryAsync<EmpleadoEntity>(sql);
                return result.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los empleados", ex);

            }
        }
    }
}
