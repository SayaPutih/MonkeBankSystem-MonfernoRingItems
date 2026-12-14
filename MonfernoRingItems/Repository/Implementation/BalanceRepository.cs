using Microsoft.EntityFrameworkCore;
using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Repository.Interface;

namespace MonfernoRingItems.Repository.Implementation
{
    public class BalanceRepository : IBalanceRepository
    {
        private readonly AppDbContext _context;
        public BalanceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<long> GetBalance(Guid Id, Guid UserId)
        {
            var balance = await _context.Balances.FirstOrDefaultAsync(x => x.Id == Id && x.UserId == UserId);
            return balance.BalanceAmount;
        }

        public async Task<Balance?> GetById(Guid Id, Guid UserId,CancellationToken ct)
        {
            var result = await _context.Balances.FirstOrDefaultAsync(x => x.Id == Id && x.UserId == UserId,ct);
            return result;
        }
    }
}
