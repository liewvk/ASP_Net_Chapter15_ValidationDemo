using System.ComponentModel.DataAnnotations;

namespace ValidationDemo.Models;

public class ContactInput
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Message { get; set; } = "";
}

