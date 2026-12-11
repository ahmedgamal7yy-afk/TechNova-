using Malaz.DAL.Context;
using Malaz.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Malaz.DAL.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext context;

        public GenericRepository(AppDbContext context)
        {
            this.context = context;
        }

        public IQueryable<T> Query() => context.Set<T>();

        public async Task<T?> GetByIdAsync(int id) => await context.Set<T>().FindAsync(id);

        public void Add(T entity) => context.Set<T>().Add(entity);

        public void Update(T entity) => context.Set<T>().Update(entity);

        public void Delete(T entity) => context.Set<T>().Remove(entity);

        public async Task SaveAsync() => await context.SaveChangesAsync();
    }
}
