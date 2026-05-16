using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public class ProfileVM
{
    public string Id { get; set; }

    [EmailAddress]
    public string Email { get; set; }   // tampil tapi disabled
    [Phone]
    [Required]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6)]
    public string? Password { get; set; }   // optional

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Password does not match")]
    public string? ConfirmPassword { get; set; } // optional

    [Required]
    public string Name { get; set; }

    [Required]
    public string Occupation { get; set; }

    [Range(0, 100)]
    public int? Experience { get; set; }

    public string? Avatar { get; set; }

    [Required]
    public string Role { get; set; }

    public IEnumerable<SelectListItem>? RoleList { get; set; }
}