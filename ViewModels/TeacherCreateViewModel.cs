using System.ComponentModel.DataAnnotations;

namespace UniversityDbApp.ViewModels;

public class TeacherCreateViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Аты-жөніңізді енгізіңіз")]
    [StringLength(100, MinimumLength = 3,
        ErrorMessage = "Аты-жөні 3 пен 100 таңба арасында болуы керек")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пән атауын енгізіңіз")]
    [StringLength(100,
        ErrorMessage = "Пән атауы 100 таңбадан аспауы керек")]
    public string Subject { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Кафедраны таңдаңыз")]
    public int DepartmentId { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        var words = (FullName ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (words.Length < 2)
        {
            yield return new ValidationResult(
                "Аты-жөні кемінде екі сөзден тұруы керек",
                new[] { nameof(FullName) });
        }
    }
}