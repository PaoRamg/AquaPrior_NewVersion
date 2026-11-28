using AquaPrior.Models;
using Microsoft.AspNetCore.Identity;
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
 }
}
