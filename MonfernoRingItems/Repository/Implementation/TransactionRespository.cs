using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Models.Transaction;
using MonfernoRingItems.Repository.Interface;

namespace MonfernoRingItems.Repository.Implementation
{
    public class TransactionRespository : ITransactionRespository
    {
        private readonly AppDbContext _context;
        public TransactionRespository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Transaction?> Create(TransactionRequestDTO dto, CancellationToken ct)
        {
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                ReferenceNumber = Random.Shared.Next(100000, 999999),
                Title = dto.Title,
                Description = dto.Description,
                Ammount = dto.Ammount,
                Status = dto.Status,
                RecieverId = dto.RecieverId,
                SenderId = dto.SenderId,
                CreatedAt = DateTime.UtcNow,
            };

            _context.Transactions.Add(transaction);
    
            await _context.SaveChangesAsync();
            //return Task.FromResult(transaction);
            return transaction;
        }
    }
}
