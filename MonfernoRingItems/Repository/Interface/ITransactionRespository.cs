using MonfernoRingItems.Entities;
using MonfernoRingItems.Models.Transaction;

namespace MonfernoRingItems.Repository.Interface
{
    public interface ITransactionRespository
    {
        Task<Transaction?> Create(TransactionRequestDTO dto, CancellationToken ct);    
    }
}
