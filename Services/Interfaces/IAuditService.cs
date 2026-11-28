namespace AquaPrior.Services.Interfaces;
public interface IAuditService { Task RecordAsync(string? userId, string action, string? entityName = null, int? entityId = null); }
