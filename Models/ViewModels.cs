using System.ComponentModel.DataAnnotations;

namespace PorscheSite.Models
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "Display Name")]
        public string DisplayName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class CommentViewModel
    {
        [Required]
        [StringLength(1000)]
        public string Text { get; set; } = string.Empty;

        [Required]
        public int CarId { get; set; }
    }

    public class CarWithCommentsViewModel
    {
        public int CarId { get; set; }
        public string CarName { get; set; } = string.Empty;
        public string ImageFile { get; set; } = string.Empty;
        public List<CommentDisplayViewModel> Comments { get; set; } = new();
    }

    public class CommentDisplayViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CarName { get; set; } = string.Empty;
        public int CarId { get; set; }
    }

    public class CarDetailsViewModel
    {
        public int CarId { get; set; }
        public string CarName { get; set; } = string.Empty;
        public string ImageFile { get; set; } = string.Empty;
        public string FeaturesEn { get; set; } = string.Empty;
        public string BenefitsEn { get; set; } = string.Empty;
        public string FeaturesBg { get; set; } = string.Empty;
        public string BenefitsBg { get; set; } = string.Empty;
    }

    public class DashboardViewModel
    {
        public string DisplayName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<CommentDisplayViewModel> MyComments { get; set; } = new();
    }
}
