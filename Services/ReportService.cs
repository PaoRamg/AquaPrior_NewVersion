using AquaPrior.Models;
using AquaPrior.Repositories;
using AquaPrior.Services.Interfaces;
using AquaPrior.ViewModels;
using Microsoft.EntityFrameworkCore;
namespace AquaPrior.Services;
public class ReportService : IReportService
{
    private readonly IRepository<Report> _reports; private readonly IRepository<Incident> _incidents; private readonly IRepository<City> _cities; private readonly IPrioritizationService _priority; private readonly IAuditService _audit; private readonly IWebHostEnvironment _env;
    public ReportService(IRepository<Report> reports,IRepository<Incident> incidents,IRepository<City> cities,IPrioritizationService priority,IAuditService audit,IWebHostEnvironment env){_reports=reports;_incidents=incidents;_cities=cities;_priority=priority;_audit=audit;_env=env;}
    public async Task<int> CreateAsync(string userId,CreateReportViewModel model,IFormFile? evidence)
    {
        var city = await _cities.Query().FirstOrDefaultAsync(x => x.Id == model.CityId && x.IsActive && x.Department.IsActive);
        if (city == null) throw new InvalidOperationException("Selecciona una ciudad activa del catálogo");
        string? path=null;
        if(evidence is { Length: > 0 })
        {
            if(evidence.Length>5*1024*1024) throw new InvalidOperationException("La imagen no debe superar 5 MB.");
            var ext=Path.GetExtension(evidence.FileName).ToLowerInvariant(); if(!new[]{".jpg",".jpeg",".png",".webp"}.Contains(ext)) throw new InvalidOperationException("Formato no permitido. Usa JPG, PNG o WEBP.");
            var folder=Path.Combine(_env.WebRootPath,"uploads"); Directory.CreateDirectory(folder); var name=$"{Guid.NewGuid():N}{ext}";
            await using var fs=File.Create(Path.Combine(folder,name)); await evidence.CopyToAsync(fs); path="/uploads/"+name;
        }
        var now=DateTime.UtcNow;
        var candidates=await _incidents.Query().Where(x=>x.Type==model.Type && x.LastReportedAt>=now.AddHours(-48)).ToListAsync();
        var match=candidates.Where(x=>DistanceKm(x.CenterLatitude,x.CenterLongitude,model.Latitude,model.Longitude)<=0.5).OrderBy(x=>DistanceKm(x.CenterLatitude,x.CenterLongitude,model.Latitude,model.Longitude)).FirstOrDefault();
        Incident incident;
        if(match==null){incident=new Incident{Type=model.Type,District=city.Name,CityId=city.Id,CenterLatitude=model.Latitude,CenterLongitude=model.Longitude,FirstReportedAt=now,LastReportedAt=now};await _incidents.AddAsync(incident);await _incidents.SaveChangesAsync();}
        else { incident=match; incident.LastReportedAt=now; incident.ReportCount++; incident.CityId=city.Id; incident.District=city.Name; incident.CenterLatitude=(incident.CenterLatitude+model.Latitude)/2; incident.CenterLongitude=(incident.CenterLongitude+model.Longitude)/2; _incidents.Update(incident); await _incidents.SaveChangesAsync(); }
        var report=new Report{UserId=userId,Type=model.Type,Description=model.Description,District=city.Name,CityId=city.Id,Address=model.Address,Latitude=model.Latitude,Longitude=model.Longitude,OccurredAt=DateTime.SpecifyKind(model.OccurredAt,DateTimeKind.Local).ToUniversalTime(),EvidencePath=path,IncidentId=incident.Id};
        await _reports.AddAsync(report); await _reports.SaveChangesAsync();
        // Para el prototipo, número de reportes asociados es una señal de alcance; no equivale a hogares únicos.
        incident.ReportCount=await _reports.Query().CountAsync(x=>x.IncidentId==incident.Id);
        incident.AffectedHouseholds=Math.Max(incident.AffectedHouseholds,model.AffectedHouseholdsEstimate ?? 0);
        incident.DurationHours=Math.Max(incident.DurationHours ?? 0, Math.Max(0,(now-report.OccurredAt).TotalHours));
        if(model.EssentialServiceAffected == true) incident.EssentialServiceAffected=true;
        else if(!incident.EssentialServiceAffected.HasValue && model.EssentialServiceAffected.HasValue) incident.EssentialServiceAffected=model.EssentialServiceAffected;
        if(model.Severity.HasValue) incident.Severity=Math.Max(incident.Severity ?? 1,model.Severity.Value);
        incident.GeographicScope=incident.ReportCount>=5?3:incident.ReportCount>=2?2:1;
        _incidents.Update(incident); await _incidents.SaveChangesAsync(); await _priority.RecalculateAsync(incident);
        await _audit.RecordAsync(userId,"Registro de reporte","Report",report.Id); return report.Id;
    }
    public Task<List<Incident>> GetPublicIncidentsAsync()=>_incidents.Query().Include(x=>x.Reports).OrderByDescending(x=>x.PriorityScore).ThenByDescending(x=>x.LastReportedAt).ToListAsync();
    public Task<List<Report>> GetUserReportsAsync(string userId)=>_reports.Query().Include(x=>x.Incident).Where(x=>x.UserId==userId).OrderByDescending(x=>x.CreatedAt).ToListAsync();
    public Task<Incident?> GetIncidentAsync(int id)=>_incidents.Query().Include(x=>x.Reports).Include(x=>x.Reviews).ThenInclude(x=>x.OfficialUser).FirstOrDefaultAsync(x=>x.Id==id);
    private static double DistanceKm(double lat1,double lon1,double lat2,double lon2){const double r=6371;var dLat=ToRad(lat2-lat1);var dLon=ToRad(lon2-lon1);var a=Math.Sin(dLat/2)*Math.Sin(dLat/2)+Math.Cos(ToRad(lat1))*Math.Cos(ToRad(lat2))*Math.Sin(dLon/2)*Math.Sin(dLon/2);return r*2*Math.Atan2(Math.Sqrt(a),Math.Sqrt(1-a));}
    private static double ToRad(double d)=>d*Math.PI/180;
}
