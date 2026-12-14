using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Models.Transaction;
using MonfernoRingItems.Models.TransactionEntry;
using MonfernoRingItems.Repository.Interface;

namespace MonfernoRingItems.Repository.Implementation
{
    public class TransactionEntryRepository : ITransactionEntryRepository
    {
        private readonly AppDbContext _context;
        public TransactionEntryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TransactionEntry?> Create(TransactionEntryRequestDTO dto, CancellationToken ct)
        {
            var TransactionEntry = new TransactionEntry
            {
                Id = Guid.NewGuid(),
                Ammount = dto.Ammount,
                Type = dto.Type,
                TransactionId = dto.TransactionId,
                BalanceId = dto.BalanceId,
            };

            _context.TransactionEntries.Add(TransactionEntry);
            await _context.SaveChangesAsync();
            return TransactionEntry;
        }
    }
}
