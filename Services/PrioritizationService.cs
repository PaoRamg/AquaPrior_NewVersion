using AquaPrior.Models;
using AquaPrior.Repositories;
using AquaPrior.Services.Interfaces;
namespace AquaPrior.Services;
public class PrioritizationService : IPrioritizationService
{
    private readonly IPrioritizationStrategy _strategy; private readonly IRepository<Incident> _repo;
    public PrioritizationService(IPrioritizationStrategy strategy, IRepository<Incident> repo) { _strategy=strategy; _repo=repo; }
    public async Task RecalculateAsync(Incident incident)
    {
        var result=_strategy.Calculate(incident); incident.PriorityScore=result.Score; incident.DataCoverage=result.Coverage; incident.PriorityLabel=result.Label;
        _repo.Update(incident); await _repo.SaveChangesAsync();
    }
}
