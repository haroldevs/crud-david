using Domain.Entities;

namespace Domain.IRepositories
{
    public interface IEmpleadoRepository
    {
        Task<List<EmpleadoEntity>> GetAll();
    }
}
