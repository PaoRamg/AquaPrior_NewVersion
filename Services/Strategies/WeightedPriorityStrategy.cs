using AquaPrior.Models;
using AquaPrior.Services.Interfaces;
namespace AquaPrior.Services.Strategies;
// Strategy: criterios ponderados configurables. Los pesos son iniciales para el prototipo, no oficiales.
public class WeightedPriorityStrategy : IPrioritizationStrategy
{
    private static readonly (double Weight, Func<Incident,double?> Value)[] Criteria =
    {
        (0.30, x => x.AffectedHouseholds > 0 ? Math.Min(5, Math.Max(1, x.AffectedHouseholds / 20.0 + 1)) : null),
        (0.25, x => x.DurationHours.HasValue ? Math.Min(5, Math.Max(1, x.DurationHours.Value / 12.0 + 1)) : null),
        (0.20, x => x.EssentialServiceAffected.HasValue ? (x.EssentialServiceAffected.Value ? 5 : 1) : null),
        (0.15, x => x.Severity.HasValue ? Math.Clamp(x.Severity.Value,1,5) : null),
        (0.10, x => x.GeographicScope.HasValue ? Math.Clamp(x.GeographicScope.Value,1,5) : null)
    };
    public PriorityResult Calculate(Incident incident)
    {
        double availableWeight = 0, weighted = 0;
        foreach (var c in Criteria)
        {
            var value = c.Value(incident);
            if (value.HasValue) { availableWeight += c.Weight; weighted += (value.Value / 5.0) * c.Weight; }
        }
        if (availableWeight == 0) return new(0, 0, "Sin datos suficientes");
        var score = Math.Round(weighted / availableWeight * 100, 1);
        var coverage = Math.Round(availableWeight * 100, 0);
        var label = coverage < 50 ? "Provisional" : score >= 75 ? "Alta" : score >= 45 ? "Media" : "Baja";
        return new(score, coverage, label);
    }
}
