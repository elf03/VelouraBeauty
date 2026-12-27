using Microsoft.AspNetCore.Mvc;
using VelouraBeauty.Data;
using VelouraBeauty.Models;

namespace VelouraBeauty.Controllers;

public class MakeupProductController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public MakeupProductController(
        AppDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // Ürünleri listeler
    public IActionResult Index()
    {
        var products = _context.MakeupProducts.ToList();
        return View(products);
    }
    // Ürünleri kart görünümünde listeler
public IActionResult Cards()
{
    var products = _context.MakeupProducts.ToList();
    return View(products);
}

    // Ürün detay sayfasını açar
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.MakeupProducts.FindAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    // Ürün ekleme formunu açar
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Yeni ürünü kaydeder
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        MakeupProduct product,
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
                product.ImagePath = await SaveImage(image, extension);
            }
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _context.MakeupProducts.Add(product);
        await _context.SaveChangesAsync();

        return Redirect("/#urunler");
    }

    // Ürün düzenleme formunu açar
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.MakeupProducts.FindAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    // Düzenlenen ürünü kaydeder
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        MakeupProduct product,
        IFormFile? image)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        var existingProduct = await _context.MakeupProducts.FindAsync(id);

        if (existingProduct is null)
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
                product.ImagePath = await SaveImage(image, extension);
            }
        }
        else
        {
            // Yeni görsel seçilmediyse eski görseli korur
            product.ImagePath = existingProduct.ImagePath;
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        existingProduct.Name = product.Name;
        existingProduct.Brand = product.Brand;
        existingProduct.Renk = product.Renk;
        existingProduct.ProductType = product.ProductType;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.ImagePath = product.ImagePath;

        await _context.SaveChangesAsync();

        return Redirect("/#urunler");
    }

    // Silme onay sayfasını açar
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.MakeupProducts.FindAsync(id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    // Ürünü siler
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.MakeupProducts.FindAsync(id);

        if (product is not null)
        {
            _context.MakeupProducts.Remove(product);
            await _context.SaveChangesAsync();
        }

        return Redirect("/#urunler");
    }

    // Görseli wwwroot/images klasörüne kaydeder
    private async Task<string> SaveImage(IFormFile image, string extension)
    {
        var imagesFolder = Path.Combine(
            _environment.WebRootPath,
            "images");

        Directory.CreateDirectory(imagesFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(imagesFolder, fileName);

        using var stream = new FileStream(filePath, FileMode.Create);
        await image.CopyToAsync(stream);

        return $"/images/{fileName}";
    }
}