using AquaPrior.Services.Interfaces;
using AquaPrior.Models;
using Microsoft.AspNetCore.Mvc;
namespace AquaPrior.Controllers;
public class HomeController : Controller
{
 private readonly IReportService _reports; public HomeController(IReportService reports)=>_reports=reports;
 public async Task<IActionResult> Index(){var incidents=await _reports.GetPublicIncidentsAsync();ViewBag.Incidents=incidents;ViewBag.ReportCount=incidents.Sum(x=>x.Reports.Count);ViewBag.AffectedZones=incidents.Count;ViewBag.Verified=incidents.Count(x=>x.Status!=ReportStatus.Recibido&&x.Status!=ReportStatus.Agrupado);return View();}
 [HttpGet]
 public IActionResult TerminosYCondiciones() => View();

 [HttpGet]
 public IActionResult PoliticaDePrivacidad() => View();

 public IActionResult Error()=>View();
}
