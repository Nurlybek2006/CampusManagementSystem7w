using Microsoft.AspNetCore.Identity;

namespace CampusManagementSystem.Models;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
