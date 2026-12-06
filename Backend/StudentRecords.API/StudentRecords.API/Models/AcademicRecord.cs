
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentRecords.API.Models
{
    public class AcademicRecord
    {
        [Key]
        public int RecordId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Marks { get; set; }

        [Required]
        [MaxLength(5)]
        public string Grade { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Remarks { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property: Each academic record belongs to one student.
        [ForeignKey(nameof(StudentId))]
        public User? Student { get; set; }
    }
}
