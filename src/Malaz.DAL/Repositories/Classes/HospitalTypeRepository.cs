using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes;

public class HospitalTypeRepository : GenericRepository<HospitalType>, IHospitalTypeRepository
{
    public HospitalTypeRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<(int Id, string Name)>> GetActiveHospitalTypesAsync()
    {
        var types = await context.Set<HospitalType>()
            .AsNoTracking()
            .Where(ht => ht.Hospitals.Any(h => h.IsActive))
            .OrderBy(ht => ht.Name)
            .Select(ht => new { ht.Id, ht.Name })
            .ToListAsync();

        return types
            .Select(ht => (ht.Id, ht.Name))
            .ToList();
    }
}
