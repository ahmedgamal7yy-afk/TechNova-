using Malaz.DAL.Entities;


namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IHospitalTypeRepository : IGenericRepository<HospitalType> 
    {
        public  Task<List<(int Id, string Name)>> GetActiveHospitalTypesAsync();
    }
}
