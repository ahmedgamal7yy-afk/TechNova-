using Malaz.DAL.Entities;

namespace Malaz.DAL.Repositories.Interfaces
{
    public interface IReservationRepository : IGenericRepository<Reservation>
    {
        Task<List<Reservation>> GetByUserIdAsync(string userId);
    }
}