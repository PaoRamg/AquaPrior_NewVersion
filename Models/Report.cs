using System.ComponentModel.DataAnnotations;
namespace AquaPrior.Models;
public enum IncidentType { SinAgua, BajaPresion, PosibleFuga }
public enum ReportStatus { Recibido, Agrupado, EnRevision, AtencionComunicada, FinalizadoComunicado }
public class Report
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [Required] public IncidentType Type { get; set; }
    [Required, StringLength(600)] public string Description { get; set; } = "";
    [Required, StringLength(160)] public string District { get; set; } = "";
    public int? CityId { get; set; }
    public City? City { get; set; }
    [StringLength(300)] public string? Address { get; set; }
    [Range(-90,90)] public double Latitude { get; set; }
    [Range(-180,180)] public double Longitude { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [StringLength(300)] public string? EvidencePath { get; set; }
    public int? IncidentId { get; set; }
    public Incident? Incident { get; set; }
}
