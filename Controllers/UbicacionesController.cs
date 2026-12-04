using AquaPrior.Data;
using AquaPrior.Models;
using AquaPrior.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AquaPrior.Controllers;

[Authorize(Roles = "Administrador")]
public class UbicacionesController : Controller
{
    private readonly ApplicationDbContext _db;

    public UbicacionesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Index(int? departamentoId)
    {
        var departments = await _db.Departments.AsNoTracking()
            .Include(x => x.Cities)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var selectedId = departments.Any(x => x.Id == departamentoId)
            ? departamentoId
            : departments.FirstOrDefault()?.Id;

        return View(new UbicacionesIndexViewModel
        {
            Departments = departments,
            SelectedDepartmentId = selectedId
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearDepartamento(string name)
    {
        name = (name ?? "").Trim();
        if (name.Length is < 2 or > 100)
        {
            TempData["Error"] = "El departamento debe tener entre 2 y 100 caracteres";
            return RedirectToAction(nameof(Index));
        }

        if (await _db.Departments.AnyAsync(x => x.Name == name))
        {
            TempData["Error"] = "Ya existe un departamento con ese nombre";
            return RedirectToAction(nameof(Index));
        }

        var department = new Department { Name = name, IsActive = true };
        _db.Departments.Add(department);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Departamento creado";
        return RedirectToAction(nameof(Index), new { departamentoId = department.Id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarDepartamento(int id, string name)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null) return NotFound();

        name = (name ?? "").Trim();
        if (name.Length is < 2 or > 100 || await _db.Departments.AnyAsync(x => x.Id != id && x.Name == name))
        {
            TempData["Error"] = "Revisa el nombre: debe ser único y tener entre 2 y 100 caracteres";
            return RedirectToAction(nameof(Index), new { departamentoId = id });
        }

        department.Name = name;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Departamento actualizado";
        return RedirectToAction(nameof(Index), new { departamentoId = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarDepartamento(int id)
    {
        var department = await _db.Departments.Include(x => x.Cities).FirstOrDefaultAsync(x => x.Id == id);
        if (department == null) return NotFound();
        if (department.Cities.Count > 0)
        {
            TempData["Error"] = "No se puede eliminar un departamento que todavía tiene ciudades. Elimina o reasigna primero sus detalles";
            return RedirectToAction(nameof(Index), new { departamentoId = id });
        }

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Departamento eliminado";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearCiudad(int departmentId, string name, decimal latitude, decimal longitude)
    {
        name = (name ?? "").Trim();
        var department = await _db.Departments.FindAsync(departmentId);
        if (department == null) return NotFound();
        if (!ValidCity(name, latitude, longitude) || await _db.Cities.AnyAsync(x => x.DepartmentId == departmentId && x.Name == name))
        {
            TempData["Error"] = "Revisa el nombre y las coordenadas. La ciudad debe ser única dentro del departamento y tener latitud entre -90 y 90 y longitud entre -180 y 180";
            return RedirectToAction(nameof(Index), new { departamentoId = departmentId });
        }

        _db.Cities.Add(new City
        {
            DepartmentId = departmentId,
            Name = name,
            Latitude = latitude,
            Longitude = longitude,
            IsActive = true
        });
        await _db.SaveChangesAsync();
        TempData["Success"] = "Ciudad agregada al departamento";
        return RedirectToAction(nameof(Index), new { departamentoId = departmentId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarCiudad(int id, string name, decimal latitude, decimal longitude, bool isActive, int departmentId)
    {
        var city = await _db.Cities.FirstOrDefaultAsync(x => x.Id == id);
        if (city == null) return NotFound();

        name = (name ?? "").Trim();
        if (!ValidCity(name, latitude, longitude) ||
            await _db.Cities.AnyAsync(x => x.Id != id && x.DepartmentId == city.DepartmentId && x.Name == name))
        {
            TempData["Error"] = "Revisa el nombre y las coordenadas de la ciudad";
            return RedirectToAction(nameof(Index), new { departamentoId = city.DepartmentId });
        }

        city.Name = name;
        city.Latitude = latitude;
        city.Longitude = longitude;
        city.IsActive = isActive;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Ciudad y coordenadas actualizadas";
        return RedirectToAction(nameof(Index), new { departamentoId = city.DepartmentId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarCiudad(int id, int departmentId)
    {
        var city = await _db.Cities.FirstOrDefaultAsync(x => x.Id == id && x.DepartmentId == departmentId);
        if (city == null) return NotFound();

        var isUsed = await _db.Reports.AnyAsync(x => x.CityId == id) ||
                     await _db.Incidents.AnyAsync(x => x.CityId == id);
        if (isUsed)
        {
            TempData["Error"] = "La ciudad ya está asociada a reportes. Desactívala para conservar el historial";
            return RedirectToAction(nameof(Index), new { departamentoId = departmentId });
        }

        _db.Cities.Remove(city);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Ciudad eliminada";
        return RedirectToAction(nameof(Index), new { departamentoId = departmentId });
    }

    private static bool ValidCity(string name, decimal latitude, decimal longitude) =>
        name.Length is >= 2 and <= 120 && latitude is >= -90 and <= 90 && longitude is >= -180 and <= 180;
}
