using System.ComponentModel.DataAnnotations;
namespace AquaPrior.ViewModels;
public class RegisterViewModel
{
    [Required, StringLength(120)] 
    public string FullName {get;set;}="";


    [Required,EmailAddress] 
    public string Email {get;set;}="";


    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 8,
       ErrorMessage = "La contraseña debe tener al menos {2} caracteres.")]
    public string Password { get; set; } = string.Empty;


    [Required,DataType(DataType.Password),Compare(nameof(Password))] 
    public string ConfirmPassword {get;set;}="";
}
