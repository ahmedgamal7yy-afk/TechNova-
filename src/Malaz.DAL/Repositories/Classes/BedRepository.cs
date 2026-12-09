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

        public async Task<List<Bed>> GetAvailableBedsAsync(int departmentId, BedType? bedType = null)
        {
            var query = context.Set<Bed>()
                .Include(b => b.Department)
                .Where(b => b.DepartmentId == departmentId
                         && b.Department != null
                         && b.Department.IsActive
                         && b.Status == BedStatus.Available);

            if (bedType.HasValue)
            {
                query = query.Where(b => b.BedType == bedType.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<List<Bed>> GetAvailableBedsByDepartmentNameAsync(string departmentName, BedType? bedType = null)
        {
            var normalizedName = departmentName.Trim();

            var query = context.Set<Bed>()
                .Include(b => b.Department)
                .Where(b => b.Department != null
                         && b.Department.IsActive
                         && b.Department.Name.Trim() == normalizedName
                         && b.Status == BedStatus.Available);

            if (bedType.HasValue)
            {
                query = query.Where(b => b.BedType == bedType.Value);
            }

            return await query.ToListAsync();
        }
    }
}