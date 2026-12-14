using MonfernoRingItems.Entities;
using MonfernoRingItems.Models.TransactionEntry;

namespace MonfernoRingItems.Repository.Interface
{
    public interface ITransactionEntryRepository
    {
        Task<TransactionEntry?> Create(TransactionEntryRequestDTO dto, CancellationToken ct);
    }
}
