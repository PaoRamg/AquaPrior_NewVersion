using AquaPrior.Data;
using Microsoft.EntityFrameworkCore;
namespace AquaPrior.Repositories;
public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _db;
    public Repository(ApplicationDbContext db) => _db = db;
    public IQueryable<T> Query() => _db.Set<T>().AsQueryable();
    public Task<T?> GetByIdAsync(int id) => _db.Set<T>().FindAsync(id).AsTask();
    public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);
    public void Update(T entity) => _db.Set<T>().Update(entity);
    public void Remove(T entity) => _db.Set<T>().Remove(entity);
    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}
