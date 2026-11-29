using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UniversityDbApp.Data;
using UniversityDbApp.Models;
using UniversityDbApp.ViewModels;

namespace UniversityDbApp.Controllers;

[Authorize]
public class TeachersController : Controller
{
    private readonly AppDbContext _db;

    public TeachersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadDepartments();
        return View(new TeacherCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        TeacherCreateViewModel model)
    {
        if (ModelState.IsValid)
        {
            bool departmentExists = await _db.Departments
                .AnyAsync(d => d.Id == model.DepartmentId);

            if (!departmentExists)
            {
                ModelState.AddModelError(
                    nameof(model.DepartmentId),
                    "Таңдалған кафедра табылмады.");
            }
        }

        if (!ModelState.IsValid)
        {
            await LoadDepartments();
            return View(model);
        }

        var teacher = new Teacher
        {
            FullName = model.FullName,
            Subject = model.Subject,
            DepartmentId = model.DepartmentId
        };

        _db.Teachers.Add(teacher);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Оқытушы сәтті тіркелді!";
        return RedirectToAction(nameof(Create));
    }

    private async Task LoadDepartments()
    {
        ViewBag.Departments = new SelectList(
            await _db.Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToListAsync(),
            "Id",
            "Name");
    }
}