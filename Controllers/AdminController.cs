using AquaPrior.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AquaPrior.Data;
namespace AquaPrior.Controllers;
[Authorize(Roles="Administrador")]
public class AdminController : Controller
{
 private readonly UserManager<ApplicationUser> _users;private readonly ApplicationDbContext _db;
 public AdminController(UserManager<ApplicationUser> users,ApplicationDbContext db){_users=users;_db=db;}
 public async Task<IActionResult> Index(){ViewBag.Users=await _users.Users.OrderBy(x=>x.Email).ToListAsync();ViewBag.Logs=await _db.AuditLogs.OrderByDescending(x=>x.CreatedAt).Take(20).ToListAsync();return View();}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> AutorizarFuncionario(string userId){var user=await _users.FindByIdAsync(userId);if(user==null)return NotFound();user.IsInstitutionalApproved=true;await _users.UpdateAsync(user);if(!await _users.IsInRoleAsync(user,"Funcionario"))await _users.AddToRoleAsync(user,"Funcionario");TempData["Success"]="Funcionario autorizado.";return RedirectToAction(nameof(Index));}
}
