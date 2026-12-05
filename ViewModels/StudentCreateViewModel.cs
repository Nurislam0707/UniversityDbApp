using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace UniversityDbApp.ViewModels;

public class StudentCreateViewModel
{
    [Required(ErrorMessage = "Студенттің атын енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Студенттің тегін енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығын енгізіңіз.")]
    [StringLength(150)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [Display(Name = "Профиль суреті")]
    public IFormFile? ProfileImage { get; set; }
}
