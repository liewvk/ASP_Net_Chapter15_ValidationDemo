using Microsoft.AspNetCore.Mvc;

namespace ValidationDemo.Controllers;

public class AnnouncementController : Controller
{
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<AnnouncementController>
        _logger;

    public AnnouncementController(
        IWebHostEnvironment env,
        ILogger<AnnouncementController> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        string path = Path.Combine(
            _env.ContentRootPath, "Data",
            "announcement.txt");
        try
        {
            string message =
                await System.IO.File.ReadAllTextAsync(path);
            return Content(message, "text/plain");
        }
        catch (IOException ex)
        {
            _logger.LogError(ex,
                "Announcement file could not be read.");
            return StatusCode(503,
                "Announcement temporarily unavailable.");
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex,
                "Announcement file access denied.");
            return StatusCode(503,
                "Announcement temporarily unavailable.");
        }
    }
}
