using Malaz.DAL.Context;
using Malaz.DAL.Entities;
using Malaz.DAL.Repositories.Interfaces;


namespace Malaz.DAL.Repositories.Classes
{
    public class UserRepository : GenericRepository<ApplicationUser>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

    }
}
