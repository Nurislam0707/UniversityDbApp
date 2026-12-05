using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace UniversityDbApp.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Атыңызды енгізіңіз")]
    [StringLength(100)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегіңізді енгізіңіз")]
    [StringLength(100)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығыңызды енгізіңіз")]
    [StringLength(150)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email енгізіңіз")]
    [EmailAddress(ErrorMessage = "Email форматы дұрыс емес")]
    [StringLength(256)]
    [Display(Name = "Электрондық пошта")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз енгізіңіз")]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Құпиясөз кемінде 8 таңба болуы керек")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді қайталаңыз")]
    [DataType(DataType.Password)]
    [Compare("Password",
        ErrorMessage = "Құпиясөздер сәйкес келмейді")]
    [Display(Name = "Құпиясөзді қайталау")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Профиль суреті")]
    public IFormFile? ProfileImage { get; set; }
}
