using AquaPrior.Models;
using System.ComponentModel.DataAnnotations;
namespace AquaPrior.ViewModels;
public class CreateReportViewModel
{
    [Required] public IncidentType Type { get; set; }
    [Required, StringLength(600,MinimumLength=10)] public string Description { get; set; } = "";
    [Required(ErrorMessage = "Selecciona una ciudad o distrito")]
    public int? CityId { get; set; }
    [StringLength(300)] public string? Address { get; set; }
    [Range(-90,90)] public double Latitude { get; set; }
    [Range(-180,180)] public double Longitude { get; set; }
    [Required] public DateTime OccurredAt { get; set; } = DateTime.Now;
    [Range(0,10000)] public int? AffectedHouseholdsEstimate { get; set; }
    public bool? EssentialServiceAffected { get; set; }
    [Range(1,5)] public int? Severity { get; set; }
}
