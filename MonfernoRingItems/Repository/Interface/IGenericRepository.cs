namespace MonfernoRingItems.Repository.Interface
{
    public interface IGenericRepository<T,TResult> 
    {
        Task<T?> GetById(Guid Id,CancellationToken ct);
        //Task<ICollection<T?>> GetAll(Guid UserId, CancellationToken ct);
        Task Create(T item, CancellationToken ct);
        Task Update(T item, CancellationToken ct);
        Task Delete(Guid Id, CancellationToken ct);
    }
}
