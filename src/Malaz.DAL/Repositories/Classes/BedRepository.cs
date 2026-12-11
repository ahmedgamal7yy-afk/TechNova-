using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Enums;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes
{
    public class BedRepository : GenericRepository<Bed>, IBedRepository
    {
        public BedRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Bed>> GetAvailableBedsByDepartmentNameAsync(string departmentName, BedType? bedType = null)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
            {
                return [];
            }

            var normalizedName = departmentName.Trim();

            var query = context.Set<Bed>()
                .AsNoTracking()
                .Include(b => b.Department)
                .Where(b => b.Department != null
                         && b.Department.IsActive
                         && b.Department.Name == normalizedName
                         && b.Status == BedStatus.Available);

            if (bedType.HasValue)
            {
                query = query.Where(b => b.BedType == bedType.Value);
            }

            return await query.ToListAsync();
        }
    }
}