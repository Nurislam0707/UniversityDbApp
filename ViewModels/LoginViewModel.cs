using System.ComponentModel.DataAnnotations;

namespace UniversityDbApp.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email енгізіңіз")]
    [EmailAddress(ErrorMessage = "Email форматы дұрыс емес")]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз енгізіңіз")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Мені есте сақтау")]
    public bool RememberMe { get; set; }
}