using System.ComponentModel.DataAnnotations;

namespace Common.DTOs;

public sealed class UserDto
{
    public string Id { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    public bool EmailConfirmed { get; set; }
    public string Password { get; set; } = "";

    [Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = "";

    public List<RoleSelection> RoleSelections { get; set; } = [];
}
