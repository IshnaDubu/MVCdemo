using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels;

public class StudentCreateVM
{
    [Required]
    [StringLength(80)]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Course { get; set; } = "";
}