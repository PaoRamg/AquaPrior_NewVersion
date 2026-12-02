using System.ComponentModel.DataAnnotations;

namespace AquaPrior.Models;

public class City
{
    public int Id { get; set; }

    [Required]
    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    [Required, StringLength(120)]
    public string Name { get; set; } = "";

    [Range(typeof(decimal), "-90", "90")]
    public decimal Latitude { get; set; }

    [Range(typeof(decimal), "-180", "180")]
    public decimal Longitude { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Report> Reports { get; set; } = new List<Report>();
    public ICollection<Incident> Incidents { get; set; } = new List<Incident>();
}
