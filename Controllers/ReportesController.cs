
using AquaPrior.Services.Interfaces;
using AquaPrior.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AquaPrior.Models;

namespace AquaPrior.Controllers;

[Authorize(Roles = "Ciudadano")]
public class ReportesController : Controller
{
    private readonly IReportService _service;
    private readonly UserManager<ApplicationUser> _users;

    public ReportesController(
        IReportService service,
        UserManager<ApplicationUser> users)
    {
        _service = service;
        _users = users;
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new CreateReportViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(
        CreateReportViewModel model,
        IFormFile? evidence)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var userId = _users.GetUserId(User);

            var id = await _service.CreateAsync(
                userId!,
                model,
                evidence
            );

            TempData["Success"] =
                $"Tu reporte #{id} fue registrado. " +
                "La incidencia se analizará automáticamente.";

            return RedirectToAction(nameof(MisReportes));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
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
}
