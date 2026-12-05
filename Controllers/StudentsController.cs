using UniversityDbApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityDbApp.Data;
using UniversityDbApp.Models;
using UniversityDbApp.ViewModels;

namespace UniversityDbApp.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _context;

    public StudentsController(
        UserManager<ApplicationUser> userManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? searchString, int page = 1)
    {
        const int pageSize = 5;

        searchString = searchString?.Trim();

        var query = _context.Students
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(s =>
                s.FirstName.Contains(searchString) ||
                s.LastName.Contains(searchString) ||
                s.Specialty.Contains(searchString));
        }

        var totalStudents = await query.CountAsync();

        var totalPages = (int)Math.Ceiling(
            totalStudents / (double)pageSize);

        page = Math.Clamp(
            page, 1, Math.Max(1, totalPages));

        var students = await query
            .Include(s => s.ApplicationUser)
            .OrderBy(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new StudentListViewModel
        {
            Students = students,
            SearchString = searchString,
            CurrentPage = page,
            PageSize = pageSize,
            TotalStudents = totalStudents
        };

        return View(model);
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await _context.Students
            .FindAsync(id);

        if (student == null)
        {
            return NotFound();
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        if (student.ApplicationUserId != null)
        {
            var user = await _userManager
                .FindByIdAsync(student.ApplicationUserId);

            if (user == null)
            {
                return NotFound();
            }

            if (!await _userManager.IsInRoleAsync(user, "Student")
                || await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return Forbid();
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Студентті жою мүмкін болмады.";

                return RedirectToAction(nameof(Index));
            }
        }

        _context.Students.Remove(student);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        try
        {
            var profileImages = HttpContext.RequestServices
                .GetRequiredService<ProfileImageService>();

            profileImages.Delete(student.ProfileImagePath);
        }
        catch (Exception ex)
        {
            var logger = HttpContext.RequestServices
                .GetRequiredService<ILogger<StudentsController>>();

            logger.LogError(ex,
                "Студенттің суретін жою кезінде қате шықты.");
        }


        TempData["Success"] =
            "Студент сәтті жойылды.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View(new StudentCreateViewModel());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Create(
        StudentCreateViewModel model,
        [FromServices] ProfileImageService profileImages,
        [FromServices] ILogger<StudentsController> logger)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var imageError = await profileImages
            .ValidateAsync(model.ProfileImage);

        if (imageError != null)
        {
            ModelState.AddModelError(
                nameof(model.ProfileImage),
                imageError);

            return View(model);
        }

        string? savedImagePath = null;

        try
        {
            if (model.ProfileImage != null)
            {
                savedImagePath = await profileImages
                    .SaveAsync(model.ProfileImage);
            }

            var student = new Student
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Specialty = model.Specialty.Trim(),
                ProfileImagePath = savedImagePath
            };

            _context.Students.Add(student);

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            try
            {
                profileImages.Delete(savedImagePath);
            }
            catch (Exception cleanupError)
            {
                logger.LogError(cleanupError,
                    "Суретті тазалау қатесі.");
            }

            logger.LogError(ex,
                "Студентті сақтау кезінде қате шықты.");

            ModelState.AddModelError(
                string.Empty,
                "Студентті сақтау мүмкін болмады.");

            return View(model);
        }

        TempData["Success"] =
            "Студент сәтті қосылды.";

        return RedirectToAction(nameof(Index));
    }
}
