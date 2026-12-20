using Microsoft.AspNetCore.Mvc;
using ValidationDemo.Models;

namespace ValidationDemo.Controllers;

public class CustomerController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new CustomerInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(CustomerInput input)
    {
        decimal? fee = input.Plan switch
        {
            "Basic" => 50m,
            "Premium" => 120m,
            _ => null
        };

        if (fee is null)
            ModelState.AddModelError(
                nameof(input.Plan),
                "Select a supported membership plan.");

        if (!ModelState.IsValid || fee is null)
            return View(input);

        var result = new CustomerConfirmation
        {
            FullName = input.FullName.Trim(),
            Plan = input.Plan,
            Fee = fee.Value
        };
        return View("Confirmation", result);
    }
}
