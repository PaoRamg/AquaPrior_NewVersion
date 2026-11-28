using AquaPrior.Models;
namespace AquaPrior.Services.Interfaces;
public interface IPrioritizationService { Task RecalculateAsync(Incident incident); }
