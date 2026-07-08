using Domain.Entities;

namespace Application.GetAllEmpleado
{
    public interface IGetAllEmpleado
    {
        Task<List<EmpleadoEntity>> GetAllEmpleados();
    }
}
