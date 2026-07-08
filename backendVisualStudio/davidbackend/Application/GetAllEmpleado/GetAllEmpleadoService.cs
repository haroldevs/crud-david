using Domain.Entities;
using Domain.IRepositories;

namespace Application.GetAllEmpleado
{
    public class GetAllEmpleadoService(IEmpleadoRepository repository):IGetAllEmpleado
    {
        public async Task<List<EmpleadoEntity>> GetAllEmpleados()
        {
            return await repository.GetAll();
        }
    }
}
