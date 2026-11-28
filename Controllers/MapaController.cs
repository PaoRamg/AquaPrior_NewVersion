using AquaPrior.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace AquaPrior.Controllers;
public class MapaController : Controller
{
 private readonly IReportService _service; public MapaController(IReportService service)=>_service=service;
 public async Task<IActionResult> Index(){return View(await _service.GetPublicIncidentsAsync());}
}
