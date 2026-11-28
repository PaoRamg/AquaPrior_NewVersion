using AquaPrior.Models;
using AquaPrior.ViewModels;
namespace AquaPrior.Services.Interfaces;
public interface IReportService
{
    Task<int> CreateAsync(string userId, CreateReportViewModel model, IFormFile? evidence);
    Task<List<Incident>> GetPublicIncidentsAsync();
    Task<List<Report>> GetUserReportsAsync(string userId);
    Task<Incident?> GetIncidentAsync(int id);
}
