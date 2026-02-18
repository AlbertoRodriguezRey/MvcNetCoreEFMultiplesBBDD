using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public interface IRepositoryEmpleados
    {
        Task<List<EmpleadoView>> GetEmpleadosVistaAsync();
        Task<EmpleadoView> GetDetallesEmpleadoAsync(int id);
        Task<int> InsertEmpleadoAsync(string apellido, string oficio, int salario, string departamento);
        Task<List<Departamento>> GetDepartamentosAsync();
    }
}
