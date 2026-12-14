using Microsoft.EntityFrameworkCore;
using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Repository.Interface;

namespace MonfernoRingItems.Repository.Implementation
{
    public class GenericRepository<T,TResult> : IGenericRepository<T,TResult> where T: class  
    {
        public AppDbContext _context;
        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        //public async Task<ICollection<T?>> GetAll(Guid UserId, CancellationToken ct)
        //{
        //    //Selain itu Set ini bisa di pake buat apa lagi
        //    //Get all gimana
        //    var result = await _context.Set<T>().Where(x=>x.UserId == UserId).ToListAsync();
        //    return result;
        //}

        public async Task Create(T item, CancellationToken ct)
        {
            await _context.Set<T>().AddAsync(item,ct);
            await _context.SaveChangesAsync();
        }
        public async Task<T?> GetById(Guid Id, CancellationToken ct)
        {
            return await _context.Set<T>().FindAsync(new object[] { Id }, ct);
        }

        public async Task Update(T item, CancellationToken ct)
        {
            _context.Set<T>().Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid Id, CancellationToken ct)
        {
            var T = await _context.Set<T>().FindAsync(new object[] { Id }, ct);

            if (T == null)
                throw new KeyNotFoundException("Entity not found");

            _context.Set<T>().Remove(T);
            await _context.SaveChangesAsync();
        }
    }
}
