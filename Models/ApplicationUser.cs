using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace AquaPrior.Models;
public class ApplicationUser : IdentityUser
{
    [StringLength(120)] public string FullName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsInstitutionalApproved { get; set; }
}
