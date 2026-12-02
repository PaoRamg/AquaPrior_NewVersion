using AquaPrior.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace AquaPrior.Data;
public static class SeedData
{
 public static async Task InitializeAsync(IServiceProvider services,IConfiguration config)
 {
  var roles=services.GetRequiredService<RoleManager<IdentityRole>>(); var users=services.GetRequiredService<UserManager<ApplicationUser>>();
  foreach(var role in new[]{"Ciudadano","Funcionario","Administrador"}) if(!await roles.RoleExistsAsync(role)) await roles.CreateAsync(new IdentityRole(role));
  var email=config["AdminSeed:Email"]??"admin@aquaprior.local"; var password=config["AdminSeed:Password"]??"AquaPrior2026!";
  var admin=await users.FindByEmailAsync(email);
  if(admin==null){admin=new ApplicationUser{UserName=email,Email=email,EmailConfirmed=true,FullName="Administrador AquaPrior"};var result=await users.CreateAsync(admin,password);if(result.Succeeded) await users.AddToRoleAsync(admin,"Administrador");}
  else if(!await users.IsInRoleAsync(admin,"Administrador")) await users.AddToRoleAsync(admin,"Administrador");

  var db = services.GetRequiredService<ApplicationDbContext>();
  var department = await db.Departments.FirstOrDefaultAsync(x => x.Name == "La Libertad");
  if (department == null)
  {
   department = new Department { Name = "La Libertad", IsActive = true };
   db.Departments.Add(department);
   await db.SaveChangesAsync();
  }

  // Coordenadas iniciales aproximadas del centro urbano; un administrador puede afinarlas en el CRUD.
  var cities = new (string Name, decimal Latitude, decimal Longitude)[]
  {
   ("Trujillo", -8.111600m, -79.028700m),
   ("El Porvenir", -8.083300m, -79.000000m),
   ("Florencia de Mora", -8.083000m, -79.023000m),
   ("Huanchaco", -8.082000m, -79.121000m),
   ("La Esperanza", -8.076400m, -79.043700m),
   ("Laredo", -8.089000m, -78.960000m),
   ("Moche", -8.171000m, -79.009000m),
   ("Poroto", -7.962000m, -78.765000m),
   ("Salaverry", -8.223000m, -78.977000m),
   ("Simbal", -7.976000m, -78.812000m),
   ("Víctor Larco Herrera", -8.136000m, -79.045000m)
  };

  var existingNames = await db.Cities
   .Where(x => x.DepartmentId == department.Id)
   .Select(x => x.Name)
   .ToListAsync();
  var existingSet = new HashSet<string>(existingNames, StringComparer.OrdinalIgnoreCase);
  foreach (var city in cities)
  {
   if (existingSet.Add(city.Name))
    db.Cities.Add(new City
    {
     DepartmentId = department.Id,
     Name = city.Name,
     Latitude = city.Latitude,
     Longitude = city.Longitude,
     IsActive = true
    });
  }
  await db.SaveChangesAsync();
 }
}
