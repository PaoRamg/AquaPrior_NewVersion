using AquaPrior.Models;
namespace AquaPrior.Services.Interfaces;
public interface IInstitutionalService { Task ReviewAsync(int incidentId, string userId, string comment, ReportStatus status); }
