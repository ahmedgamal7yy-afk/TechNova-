using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Enums;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes
{
    public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
    {
        public ReservationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Reservation>> GetByUserIdAsync(string userId)
        {
            return await context.Set<Reservation>()
                .AsNoTracking()
                .Include(r => r.Bed)
                    .ThenInclude(b => b.Department)
                        .ThenInclude(d => d.Hospital)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

    }
}