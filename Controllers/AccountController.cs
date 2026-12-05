using UniversityDbApp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using UniversityDbApp.Data;
using UniversityDbApp.Models;
using UniversityDbApp.ViewModels;

namespace UniversityDbApp.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;
    private readonly ILogger<AccountController> _logger;
    private readonly ProfileImageService _profileImages;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context,
        ILogger<AccountController> logger,
        ProfileImageService profileImages)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _logger = logger;
        _profileImages = profileImages;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> Register(
        RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var imageError = await _profileImages
            .ValidateAsync(model.ProfileImage);

        if (imageError != null)
        {
            ModelState.AddModelError(
                nameof(model.ProfileImage),
                imageError);

            return View(model);
        }

        var email = model.Email.Trim();

        var existingUser = await _userManager
            .FindByEmailAsync(email);

        if (existingUser != null)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "Бұл email бұрын тіркелген.");

            return View(model);
        }

        string? savedImagePath = null;
        bool committed = false;

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var user = new ApplicationUser
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = email,
                UserName = email
            };

            var result = await _userManager
                .CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            var roleResult = await _userManager
                .AddToRoleAsync(user, "Student");

            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Рөл тағайындау мүмкін болмады.");

                return View(model);
            }

            if (model.ProfileImage != null)
            {
                savedImagePath = await _profileImages
                    .SaveAsync(model.ProfileImage);
            }

            var student = new Student
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Specialty = model.Specialty.Trim(),
                ApplicationUserId = user.Id,
                ProfileImagePath = savedImagePath
            };

            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            committed = true;

            TempData["Success"] =
                "Тіркелу сәтті аяқталды!";

            return RedirectToAction("Login");
        }
        catch (Exception ex)
        {
            if (committed)
            {
                _logger.LogError(ex,
                    "Тіркелу аяқталды, бірақ кейін қате шықты.");

                return RedirectToAction("Login");
            }

            try
            {
                await transaction.RollbackAsync();
            }
            catch (Exception rollbackError)
            {
                _logger.LogError(rollbackError,
                    "Транзакцияны кері қайтару қатесі.");

                throw;
            }

            try
            {
                _profileImages.Delete(savedImagePath);
            }
            catch (Exception cleanupError)
            {
                _logger.LogError(cleanupError,
                    "Суретті тазалау кезінде қате шықты.");
            }


            _logger.LogError(ex,
                "Студентті тіркеу кезінде қате шықты.");

            ModelState.AddModelError(
                string.Empty,
                "Тіркелу мүмкін болмады. Қайталап көріңіз.");

            return View(model);
        }
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            model.Email.Trim(),
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Students");
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(
                string.Empty,
                "Аккаунт уақытша бұғатталды. Кейін қайталап көріңіз.");

            return View(model);
        }

        ModelState.AddModelError(
            string.Empty,
            "Email немесе құпиясөз дұрыс емес.");

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction("Login");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
