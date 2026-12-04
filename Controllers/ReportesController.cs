
using AquaPrior.Services.Interfaces;
using AquaPrior.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AquaPrior.Models;
using AquaPrior.Data;
using Microsoft.EntityFrameworkCore;

namespace AquaPrior.Controllers;

[Authorize(Roles = "Ciudadano")]
public class ReportesController : Controller
{
    private readonly IReportService _service;
    private readonly UserManager<ApplicationUser> _users;
    private readonly ApplicationDbContext _db;

    public ReportesController(
        IReportService service,
        UserManager<ApplicationUser> users,
        ApplicationDbContext db)
    {
        _service = service;
        _users = users;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        var model = new CreateReportViewModel
        {
            OccurredAt = DateTime.Now
        };
        await LoadCitiesAsync();
        var firstCity = await _db.Cities.AsNoTracking()
            .Where(x => x.IsActive && x.Department.IsActive)
            .OrderBy(x => x.Department.Name).ThenBy(x => x.Name)
            .FirstOrDefaultAsync();
        if (firstCity != null)
        {
            model.CityId = firstCity.Id;
            model.Latitude = (double)firstCity.Latitude;
            model.Longitude = (double)firstCity.Longitude;
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(
        CreateReportViewModel model,
        IFormFile? evidence)
    {
        if (!ModelState.IsValid)
        {
            await LoadCitiesAsync();
            return View(model);
        }

        var city = await _db.Cities.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == model.CityId && x.IsActive && x.Department.IsActive);
        if (city == null)
        {
            ModelState.AddModelError(nameof(model.CityId), "La ciudad seleccionada ya no está disponible");
            await LoadCitiesAsync();
            return View(model);
        }
        try
        {
            var userId = _users.GetUserId(User);

            var id = await _service.CreateAsync(
                userId!,
                model,
                evidence
            );

            TempData["Success"] =
                $"Tu reporte #{id} fue registrado " +
                "La incidencia se analizará automáticamente";

            return RedirectToAction(nameof(MisReportes));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            await LoadCitiesAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> MisReportes()
    {
        var userId = _users.GetUserId(User);

        var reports = await _service.GetUserReportsAsync(userId!);

        return View(reports);
    }

    private async Task LoadCitiesAsync()
    {
        ViewBag.Cities = await _db.Cities.AsNoTracking()
            .Include(x => x.Department)
            .Where(x => x.IsActive && x.Department.IsActive)
            .OrderBy(x => x.Department.Name).ThenBy(x => x.Name)
            .ToListAsync();
    }
}
