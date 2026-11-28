
using AquaPrior.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AquaPrior.Controllers;

public class ZonasController : Controller
{
    private readonly ApplicationDbContext _context;

    public ZonasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Zonas
    public async Task<IActionResult> Index()
    {
        var incidents = await _context.Incidents
            .AsNoTracking()
            .OrderByDescending(i => i.PriorityScore)
            .ToListAsync();

        return View(incidents);
    }

    // GET: Zonas/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var incident = await _context.Incidents
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id);

        if (incident == null)
        {
            return NotFound();
        }

        return View(incident);
    }
}
