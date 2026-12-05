using Microsoft.AspNetCore.Http;

namespace UniversityDbApp.Services;

public class ProfileImageService
{
    public const long MaxFileSize = 2 * 1024 * 1024;

    public async Task<string?> ValidateAsync(IFormFile? file)
    {
        if (file == null)
        {
            return null;
        }

        if (file.Length == 0)
        {
            return "Файл бос болмауы керек.";
        }

        if (file.Length > MaxFileSize)
        {
            return "Суреттің көлемі 2 МБ-тан аспауы керек.";
        }

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        if (extension != ".jpg" &&
            extension != ".jpeg" &&
            extension != ".png")
        {
            return "Тек JPG, JPEG және PNG форматтарына рұқсат.";
        }

        var expectedType = extension == ".png"
            ? "image/png"
            : "image/jpeg";

        if (!string.Equals(file.ContentType, expectedType,
            StringComparison.OrdinalIgnoreCase))
        {
            return "Файлдың MIME түрі дұрыс емес.";
        }

        using var stream = file.OpenReadStream();

        var header = new byte[8];
        var bytesRead = 0;

        while (bytesRead < header.Length)
        {
            var count = await stream.ReadAsync(
                header.AsMemory(bytesRead));

            if (count == 0)
            {
                break;
            }

            bytesRead += count;
        }

        bool isJpeg =
            bytesRead >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF;

        bool isPng =
            bytesRead >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47 &&
            header[4] == 0x0D &&
            header[5] == 0x0A &&
            header[6] == 0x1A &&
            header[7] == 0x0A;

        if (extension == ".png" && !isPng)
        {
            return "Файл PNG суретіне сәйкес келмейді.";
        }

        if ((extension == ".jpg" ||
             extension == ".jpeg") && !isJpeg)
        {
            return "Файл JPEG суретіне сәйкес келмейді.";
        }

        return null;
    }

    private readonly string _uploadDirectory;

    public ProfileImageService(IWebHostEnvironment environment)
    {
        _uploadDirectory = Path.Combine(
            environment.ContentRootPath,
            "App_Data", "uploads", "students");
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        var validationError = await ValidateAsync(file);

        if (validationError != null)
        {
            throw new InvalidDataException(validationError);
        }

        Directory.CreateDirectory(_uploadDirectory);

        var extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        var fileName = Guid.NewGuid().ToString("N") + extension;

        var fullPath = Path.Combine(
            _uploadDirectory, fileName);

        try
        {
            using var stream = new FileStream(
                fullPath, FileMode.CreateNew);

            await file.CopyToAsync(stream);
        }
        catch
        {
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            throw;
        }

        return "uploads/students/" + fileName;
    }

    public string? GetFullPath(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            return null;
        }

        const string prefix = "uploads/students/";

        if (!relativePath.StartsWith(
            prefix, StringComparison.Ordinal))
        {
            return null;
        }

        var fileName = relativePath.Substring(prefix.Length);

        if (!System.Text.RegularExpressions.Regex.IsMatch(
            fileName,
            @"\A[a-f0-9]{32}\.(jpg|jpeg|png)\z"))
        {
            return null;
        }

        return Path.Combine(_uploadDirectory, fileName);
    }

    public void Delete(string? relativePath)
    {
        var fullPath = GetFullPath(relativePath);

        if (fullPath != null && File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
}
