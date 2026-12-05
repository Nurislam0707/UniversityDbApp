using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityDbApp.Data;
using UniversityDbApp.Services;

namespace UniversityDbApp.Controllers;

[Authorize]
public class ProfileImagesController : Controller
{
    private readonly AppDbContext _context;
    private readonly ProfileImageService _profileImages;

    public ProfileImagesController(
        AppDbContext context,
        ProfileImageService profileImages)
    {
        _context = context;
        _profileImages = profileImages;
    }

    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        var fullPath = _profileImages
            .GetFullPath(student.ProfileImagePath);

        if (fullPath == null ||
            !System.IO.File.Exists(fullPath))
        {
            return NotFound();
        }

        var contentType =
            Path.GetExtension(fullPath) == ".png"
                ? "image/png"
                : "image/jpeg";

        Response.Headers["X-Content-Type-Options"] =
            "nosniff";

        Response.Headers["Cache-Control"] =
            "private, no-store";

        return PhysicalFile(fullPath, contentType);
    }
}
