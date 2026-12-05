using UniversityDbApp.Models;

namespace UniversityDbApp.ViewModels;

public class StudentListViewModel
{
    public List<Student> Students { get; set; } = new();

    public string? SearchString { get; set; }

    public int CurrentPage { get; set; }

    public int PageSize { get; set; } = 5;

    public int TotalStudents { get; set; }

    public int TotalPages =>
        (int)Math.Ceiling(
            TotalStudents / (double)PageSize);

    public bool HasPreviousPage =>
        CurrentPage > 1;

    public bool HasNextPage =>
        CurrentPage < TotalPages;
}
