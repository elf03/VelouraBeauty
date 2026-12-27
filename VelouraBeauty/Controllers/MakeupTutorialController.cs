using Microsoft.AspNetCore.Mvc;
using VelouraBeauty.Data;
using Microsoft.EntityFrameworkCore;
using VelouraBeauty.Models;

namespace VelouraBeauty.Controllers;

public class MakeupTutorialController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public MakeupTutorialController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpGet]
public async Task<IActionResult> Index()
{
    var tutorials = await _context.MakeupTutorials.ToListAsync();
    return View(tutorials);
}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        MakeupTutorial tutorial,
        IFormFile? image)
    {
        if (image is not null && image.Length > 0)
        {
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "image",
                    "Yalnızca JPG, JPEG, PNG veya WEBP görsel yükleyebilirsiniz.");
            }
            else
            {
                tutorial.ImagePath = await SaveImage(image, extension);
            }
        }

        if (!ModelState.IsValid)
        {
            return View(tutorial);
        }

        _context.MakeupTutorials.Add(tutorial);
        await _context.SaveChangesAsync();

        return Redirect("/#rehber");
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var tutorial = await _context.MakeupTutorials.FindAsync(id);

        if (tutorial is null)
        {
            return NotFound();
        }

        return View(tutorial);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var tutorial = await _context.MakeupTutorials.FindAsync(id);

        if (tutorial is null)
        {
            return NotFound();
        }

        return View(tutorial);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        MakeupTutorial tutorial,
        IFormFile? image)
    {
        if (id != tutorial.Id)
        {
            return NotFound();
        }

        var existingTutorial = await _context.MakeupTutorials.FindAsync(id);

        if (existingTutorial is null)
        {
            return NotFound();
        }

        if (image is not null && image.Length > 0)
        {
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "image",
                    "Yalnızca JPG, JPEG, PNG veya WEBP görsel yükleyebilirsiniz.");
            }
            else
            {
                tutorial.ImagePath = await SaveImage(image, extension);
            }
        }
        else
        {
            tutorial.ImagePath = existingTutorial.ImagePath;
        }

        if (!ModelState.IsValid)
        {
            return View(tutorial);
        }

        existingTutorial.Title = tutorial.Title;
        existingTutorial.Description = tutorial.Description;
        existingTutorial.Steps = tutorial.Steps;
        existingTutorial.ImagePath = tutorial.ImagePath;

        await _context.SaveChangesAsync();

        return Redirect("/#rehber");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var tutorial = await _context.MakeupTutorials.FindAsync(id);

        if (tutorial is null)
        {
            return NotFound();
        }

        return View(tutorial);
    }

  [HttpPost]
[ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var tutorial = await _context.MakeupTutorials.FindAsync(id);

    if (tutorial is null)
    {
        return NotFound();
    }

    if (!string.IsNullOrWhiteSpace(tutorial.ImagePath))
    {
        var fileName = Path.GetFileName(tutorial.ImagePath);
        var imagePath = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            fileName);

        if (System.IO.File.Exists(imagePath))
        {
            System.IO.File.Delete(imagePath);
        }
    }

    _context.MakeupTutorials.Remove(tutorial);
    await _context.SaveChangesAsync();

    return Redirect("/#rehber");
}

    private async Task<string> SaveImage(IFormFile image, string extension)
    {
        var uploadsFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads");

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }
}