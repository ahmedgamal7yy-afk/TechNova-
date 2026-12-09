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

        public async Task<List<(int Id, string Name)>> GetActiveHospitalTypesAsync()
        {
            var types = await context.Set<Hospital>()
                .Include(h => h.HospitalType)
                .Where(h => h.IsActive && h.HospitalType != null)
                .Select(h => new { h.HospitalType!.Id, h.HospitalType.Name })
                .Distinct()
                .OrderBy(t => t.Name)
                .ToListAsync();

            return types.Select(t => (t.Id, t.Name)).ToList();
        }
    }
}