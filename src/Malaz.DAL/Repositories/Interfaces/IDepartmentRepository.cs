using Malaz.DAL.Entities;

namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {

        Task<List<Department>> GetActiveDepartmentsAsync();
    }

}
