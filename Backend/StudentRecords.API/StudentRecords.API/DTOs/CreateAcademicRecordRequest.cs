
using System.ComponentModel.DataAnnotations;

namespace StudentRecords.API.DTOs
{
    public class CreateAcademicRecordRequest
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [Range(0, 100)]
        public decimal Marks { get; set; }

        [Required]
        [MaxLength(5)]
        public string Grade { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Remarks { get; set; }
    }
}
