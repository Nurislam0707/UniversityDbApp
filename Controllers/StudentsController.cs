using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UniversityDbApp.Models;

namespace UniversityDbApp.Controllers;

[Authorize]
public class StudentsController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public StudentsController(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // Студенттер тізімін көрсету
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var students = await _userManager
            .GetUsersInRoleAsync("Student");

        return View(students);
    }

    // Студентті жою — тек Admin
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        var student = await _userManager
            .FindByIdAsync(id);

        if (student == null)
        {
            return NotFound();
        }

        if (!await _userManager.IsInRoleAsync(student, "Student")
            || await _userManager.IsInRoleAsync(student, "Admin"))
        {
            return Forbid();
        }

        var result = await _userManager
            .DeleteAsync(student);

        if (!result.Succeeded)
        {
            TempData["Error"] =
                "Студентті жою мүмкін болмады.";

            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] =
            "Студент сәтті жойылды.";

        return RedirectToAction(nameof(Index));
    }
}