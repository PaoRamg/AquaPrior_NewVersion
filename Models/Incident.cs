using System.ComponentModel.DataAnnotations;
namespace AquaPrior.Models;
public class Incident
{
    public int Id { get; set; }
    public IncidentType Type { get; set; }
    [Required, StringLength(160)] public string District { get; set; } = "";
    public int? CityId { get; set; }
    public City? City { get; set; }
    public double CenterLatitude { get; set; }
    public double CenterLongitude { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Recibido;
    public DateTime FirstReportedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastReportedAt { get; set; } = DateTime.UtcNow;
    public int ReportCount { get; set; }
    public int AffectedHouseholds { get; set; }
    public double? DurationHours { get; set; }
    public bool? EssentialServiceAffected { get; set; }
    public int? Severity { get; set; }
    public int? GeographicScope { get; set; }
    public double PriorityScore { get; set; }
    public double DataCoverage { get; set; }
    [StringLength(30)] public string PriorityLabel { get; set; } = "Pendiente";
    public ICollection<Report> Reports { get; set; } = new List<Report>();
    public ICollection<IncidentReview> Reviews { get; set; } = new List<IncidentReview>();
}
