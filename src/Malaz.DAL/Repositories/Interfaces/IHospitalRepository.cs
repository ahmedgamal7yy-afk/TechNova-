using Malaz.DAL.Entities;

namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IHospitalRepository : IGenericRepository<Hospital>
    {

        Task<List<Hospital>> GetActiveHospitalsAsync(int? hospitalTypeId = null);
    }
}
