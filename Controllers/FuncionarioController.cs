using AquaPrior.Models;
using AquaPrior.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace AquaPrior.Controllers;
[Authorize(Roles="Funcionario,Administrador")]
public class FuncionarioController : Controller
{
 private readonly IReportService _reports;private readonly IInstitutionalService _institutional;private readonly UserManager<ApplicationUser> _users;
 public FuncionarioController(IReportService r,IInstitutionalService i,UserManager<ApplicationUser> u){_reports=r;_institutional=i;_users=u;}
 public async Task<IActionResult> Index()=>View(await _reports.GetPublicIncidentsAsync());
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Revisar(int id,string comment,ReportStatus status){if(string.IsNullOrWhiteSpace(comment)){TempData["Error"]="Escribe una observación.";return RedirectToAction(nameof(Detalle),new{id});}await _institutional.ReviewAsync(id,_users.GetUserId(User)!,comment,status);TempData["Success"]="La revisión quedó registrada.";return RedirectToAction(nameof(Detalle),new{id});}
 public async Task<IActionResult> Detalle(int id){var incident=await _reports.GetIncidentAsync(id);return incident==null?NotFound():View(incident);}
}
