using MonfernoRingItems.Entities;

namespace MonfernoRingItems.Repository.Interface
{
    public interface IBalanceRepository
    {
        Task<long> GetBalance(Guid Id,Guid UserId);
        Task<Balance?> GetById(Guid Id, Guid UserId, CancellationToken ct);
    }
}
