using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes
{
    // الوحيد اللي مسموحله يتكلم مع context
    public class HospitalRepository : GenericRepository<Hospital>, IHospitalRepository 
    {
        public HospitalRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Hospital>> GetActiveHospitalsAsync(int? hospitalTypeId = null)
        {
            var query = context.Set<Hospital>()
                .Include(h => h.HospitalType)
                .Where(h => h.IsActive);

            if (hospitalTypeId.HasValue)
            {
                query = query.Where(h => h.HospitalTypeId == hospitalTypeId.Value);
            }

            return await query.ToListAsync();
        }


    }
}