
using System.ComponentModel.DataAnnotations;

namespace StudentRecords.API.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public DateTime DOB { get; set; }

        [Required]
        [RegularExpression("^(Student|Teacher)$",
            ErrorMessage = "Designation must be Student or Teacher.")]
        public string Designation { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}
