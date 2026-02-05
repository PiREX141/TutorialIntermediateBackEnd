using System.ComponentModel.DataAnnotations;

namespace TutorialIntermediateBackEnd.Models
{
    public class UserModel
    {
        [Required]
        [Range(5, 10)]
        public int Umur { get; set; }

        [Required]
        [MinLength(5)]
        [MaxLength(20)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
