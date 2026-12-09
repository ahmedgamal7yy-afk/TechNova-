using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Department>> GetActiveDepartmentsAsync()
        {
            var activeDepts = await context.Set<Department>()
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync();

            return activeDepts
                .GroupBy(d => d.Name.Trim())
                .Select(g => g.First())
                .ToList();
        }
    }
}
