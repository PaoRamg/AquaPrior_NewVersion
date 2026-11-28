using System.ComponentModel.DataAnnotations;
namespace AquaPrior.Models;
public class IncidentReview
{
    public int Id { get; set; }
    public int IncidentId { get; set; }
    public Incident Incident { get; set; } = null!;
    [Required] public string OfficialUserId { get; set; } = "";
    public ApplicationUser? OfficialUser { get; set; }
    [Required, StringLength(800)] public string Comment { get; set; } = "";
    public ReportStatus NewStatus { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
