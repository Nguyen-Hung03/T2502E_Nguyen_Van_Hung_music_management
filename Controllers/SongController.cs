using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Music_Management.Data;
using Music_Management.Models;
using Music_Management.ViewModels;

namespace Music_Management.Controllers;

public class SongController : Controller
{
    private readonly AppDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public SongController(AppDbContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    // GET
    public async Task<IActionResult> Index(string searchTerm, int page = 1)
    {
        const int pageSize = 10;
        var query = _context.Songs.Include(s => s.Singer).Include(s => s.Composer)
            .Where(s => s.Status == 1);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(s => s.Title.Contains(searchTerm));
        }

        var totalItems = await query.CountAsync();
        var songs = await query.Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var viewModel = new SongIndexViewModel
        {
            Songs = songs,
            SearchTerm = searchTerm ?? string.Empty,
            CurrentPage = page,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var viewModel = new SongFormViewModel
        {
            ReleaseDate = DateTime.Today
        };

        await PopulateSelectionsAsync(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SongFormViewModel viewModel)
    {
        await PopulateSelectionsAsync(viewModel);

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var thumbnailUrl = await UploadThumbnailAsync(viewModel.ThumbnailFile);
        if (string.IsNullOrWhiteSpace(thumbnailUrl))
        {
            ModelState.AddModelError(nameof(viewModel.ThumbnailFile), "Vui lòng chọn ảnh thumbnail hợp lệ để tải lên Cloudinary.");
            return View(viewModel);
        }

        var song = new Song
        {
            Title = viewModel.Title.Trim(),
            Lyrics = viewModel.Lyrics ?? string.Empty,
            ThumbnailUrl = thumbnailUrl,
            Mp3Link = viewModel.Mp3Link.Trim(),
            ReleaseDate = viewModel.ReleaseDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            SingerId = viewModel.SingerId,
            ComposerId = viewModel.ComposerId,
            Status = 1
        };

        _context.Songs.Add(song);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var song = await _context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.Status == 1);

        if (song == null)
        {
            return NotFound();
        }

        var viewModel = new SongFormViewModel
        {
            Id = song.Id,
            Title = song.Title,
            Lyrics = song.Lyrics,
            ExistingThumbnailUrl = song.ThumbnailUrl,
            Mp3Link = song.Mp3Link,
            ReleaseDate = song.ReleaseDate,
            SingerId = song.SingerId,
            ComposerId = song.ComposerId
        };

        await PopulateSelectionsAsync(viewModel);
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SongFormViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return BadRequest();
        }

        await PopulateSelectionsAsync(viewModel);

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var song = await _context.Songs.FirstOrDefaultAsync(s => s.Id == id && s.Status == 1);
        if (song == null)
        {
            return NotFound();
        }

        var thumbnailUrl = viewModel.ExistingThumbnailUrl;
        if (viewModel.ThumbnailFile != null && viewModel.ThumbnailFile.Length > 0)
        {
            var uploadedUrl = await UploadThumbnailAsync(viewModel.ThumbnailFile);
            if (string.IsNullOrWhiteSpace(uploadedUrl))
            {
                ModelState.AddModelError(nameof(viewModel.ThumbnailFile), "Không thể tải ảnh thumbnail lên Cloudinary.");
                return View(viewModel);
            }

            thumbnailUrl = uploadedUrl;
        }

        song.Title = viewModel.Title.Trim();
        song.Lyrics = viewModel.Lyrics ?? string.Empty;
        song.ThumbnailUrl = thumbnailUrl ?? string.Empty;
        song.Mp3Link = viewModel.Mp3Link.Trim();
        song.ReleaseDate = viewModel.ReleaseDate;
        song.SingerId = viewModel.SingerId;
        song.ComposerId = viewModel.ComposerId;
        song.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var song = await _context.Songs
            .Include(s => s.Singer)
            .Include(s => s.Composer)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (song == null) return NotFound();

        return View(song);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var song = await _context.Songs.FirstOrDefaultAsync(s => s.Id == id && s.Status == 1);
        if (song == null) return NotFound();

        // Soft delete by setting Status to 0
        song.Status = 0;
        song.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Json(new { success = true, message = "Đã xóa mềm bài hát." });
    }

    private async Task PopulateSelectionsAsync(SongFormViewModel viewModel)
    {
        viewModel.Singers = await _context.Singers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            })
            .ToListAsync();

        viewModel.Composers = await _context.Composers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();
    }

    private async Task<string?> UploadThumbnailAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        var cloudName = _configuration["Cloudinary:CloudName"]
                        ?? _configuration["CloudinarySettings:CloudName"];
        var uploadPreset = _configuration["Cloudinary:UploadPreset"]
                           ?? _configuration["CloudinarySettings:UploadPreset"];
        var apiKey = _configuration["Cloudinary:ApiKey"]
                     ?? _configuration["CloudinarySettings:ApiKey"];
        var apiSecret = _configuration["Cloudinary:ApiSecret"]
                        ?? _configuration["CloudinarySettings:ApiSecret"];

        if (string.IsNullOrWhiteSpace(cloudName))
        {
            return null;
        }

        using var form = new MultipartFormDataContent();

        // Prefer unsigned upload preset when provided; otherwise fallback to signed upload.
        if (!string.IsNullOrWhiteSpace(uploadPreset))
        {
            form.Add(new StringContent(uploadPreset), "upload_preset");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(apiSecret))
            {
                return null;
            }

            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            var signatureBase = $"timestamp={timestamp}{apiSecret}";
            var signature = ComputeSha1(signatureBase);

            form.Add(new StringContent(timestamp), "timestamp");
            form.Add(new StringContent(apiKey), "api_key");
            form.Add(new StringContent(signature), "signature");
        }

        await using var stream = file.OpenReadStream();
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
        form.Add(fileContent, "file", file.FileName);

        var client = _httpClientFactory.CreateClient();
        var response = await client.PostAsync($"https://api.cloudinary.com/v1_1/{cloudName}/image/upload", form);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        using var jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return jsonDocument.RootElement.GetProperty("secure_url").GetString();
    }

    private static string ComputeSha1(string input)
    {
        var bytes = SHA1.HashData(Encoding.UTF8.GetBytes(input));
        var builder = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
        {
            builder.Append(b.ToString("x2"));
        }

        return builder.ToString();
    }
}