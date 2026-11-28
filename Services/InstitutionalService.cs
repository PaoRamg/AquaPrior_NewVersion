using AquaPrior.Models;
using AquaPrior.Repositories;
using AquaPrior.Services.Interfaces;
namespace AquaPrior.Services;
public class InstitutionalService : IInstitutionalService
{
    private readonly IRepository<Incident> _incidents; private readonly IRepository<IncidentReview> _reviews; private readonly IAuditService _audit;
    public InstitutionalService(IRepository<Incident> incidents,IRepository<IncidentReview> reviews,IAuditService audit){_incidents=incidents;_reviews=reviews;_audit=audit;}
    public async Task ReviewAsync(int incidentId,string userId,string comment,ReportStatus status)
    {
        var incident=await _incidents.GetByIdAsync(incidentId) ?? throw new InvalidOperationException("Incidencia no encontrada.");
        incident.Status=status; _incidents.Update(incident);
        await _reviews.AddAsync(new IncidentReview { IncidentId=incidentId, OfficialUserId=userId, Comment=comment, NewStatus=status });
        await _incidents.SaveChangesAsync(); await _reviews.SaveChangesAsync();
        await _audit.RecordAsync(userId,"Revisión institucional","Incident",incidentId);
    }
}
