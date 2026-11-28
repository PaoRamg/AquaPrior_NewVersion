using AquaPrior.Models;
using AquaPrior.Repositories;
using AquaPrior.Services.Interfaces;
namespace AquaPrior.Services;
public class AuditService : IAuditService
{
    private readonly IRepository<AuditLog> _repo;
    public AuditService(IRepository<AuditLog> repo) => _repo=repo;
    public async Task RecordAsync(string? userId,string action,string? entityName=null,int? entityId=null)
    { await _repo.AddAsync(new AuditLog { UserId=userId, Action=action, EntityName=entityName, EntityId=entityId }); await _repo.SaveChangesAsync(); }
}
