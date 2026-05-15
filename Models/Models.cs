using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace PorscheSite.Models
{
    // Extends the built-in Identity user — you can add extra fields later
    public class ApplicationUser : IdentityUser
    {
        public string? DisplayName { get; set; }
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

    public class Comment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Which car (1-5) the comment belongs to
        [Required]
        public int CarId { get; set; }

        // Who posted it
        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
    }
}
