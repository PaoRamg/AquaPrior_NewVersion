using AquaPrior.Models;

namespace AquaPrior.ViewModels;

public class UbicacionesIndexViewModel
{
    public List<Department> Departments { get; set; } = new();
    public int? SelectedDepartmentId { get; set; }
    public Department? SelectedDepartment => Departments.FirstOrDefault(x => x.Id == SelectedDepartmentId);
}
