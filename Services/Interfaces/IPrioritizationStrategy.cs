using AquaPrior.Models;
namespace AquaPrior.Services.Interfaces;
public interface IPrioritizationStrategy { PriorityResult Calculate(Incident incident); }
public record PriorityResult(double Score, double Coverage, string Label);
