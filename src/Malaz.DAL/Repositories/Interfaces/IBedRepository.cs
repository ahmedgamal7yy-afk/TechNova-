using Malaz.DAL.Entities;
using Malaz.DAL.Enums;


namespace Malaz.DAL.Repositories.Interfaces
{
 public interface IBedRepository:IGenericRepository<Bed>
    {
        Task<List<Bed>> GetAvailableBedsAsync(int departmentId, BedType? bedType = null);

        Task<List<Bed>> GetAvailableBedsByDepartmentNameAsync(string departmentName, BedType? bedType = null);
    }


}
