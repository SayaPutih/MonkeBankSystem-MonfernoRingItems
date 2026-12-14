using Microsoft.EntityFrameworkCore;
using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Models.Authentication;

namespace MonfernoRingItems.Repository.Authentication
{
    public class UserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetById(Guid Id,CancellationToken cancellationToken)
        {
            var result = await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == Id, cancellationToken);
            return result;
        }
    }
}
