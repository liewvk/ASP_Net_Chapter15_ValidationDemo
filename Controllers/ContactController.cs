using Microsoft.AspNetCore.Mvc;
using ValidationDemo.Models;

namespace ValidationDemo.Controllers;

public class ContactController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new ContactInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(ContactInput input)
    {
        if (!ModelState.IsValid)
            return View(input);

        return View("Success", input);
    }
}
