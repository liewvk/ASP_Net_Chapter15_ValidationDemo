using System.ComponentModel.DataAnnotations;

namespace ValidationDemo.Models;

public class CustomerInput
{
    [Required]
    [StringLength(80, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [Range(18, 120)]
    public int? Age { get; set; }

    [Required]
    public string Plan { get; set; } = "";

    [Required]
    [MembershipCode]
    [Display(Name = "Membership code")]
    public string Code { get; set; } = "";
}

public class CustomerConfirmation
{
    public string FullName { get; set; } = "";
    public string Plan { get; set; } = "";
    public decimal Fee { get; set; }
}

