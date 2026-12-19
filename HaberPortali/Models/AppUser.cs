using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HaberPortali.Models
{
    public class AppUser : IdentityUser
    {
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
    }
}
