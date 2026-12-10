using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class User : IdentityUser<int>
{
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public List<Ad> Ads { get; set; } = [];
    public List<Favorite> Favorites { get; set; } = [];
}