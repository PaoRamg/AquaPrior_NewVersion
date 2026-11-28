using System.ComponentModel.DataAnnotations;
namespace AquaPrior.Models;
public class AuditLog
{
    public int Id { get; set; }
    [StringLength(450)] public string? UserId { get; set; }
    [Required, StringLength(100)] public string Action { get; set; } = "";
    [StringLength(100)] public string? EntityName { get; set; }
    public int? EntityId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
