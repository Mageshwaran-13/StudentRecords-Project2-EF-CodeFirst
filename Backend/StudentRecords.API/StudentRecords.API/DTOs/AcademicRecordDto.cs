
namespace StudentRecords.API.DTOs
{
    public class AcademicRecordDto
    {
        public int RecordId { get; set; }

        public int StudentId { get; set; }

        public string Subject { get; set; } = string.Empty;

        public decimal Marks { get; set; }

        public string Grade { get; set; } = string.Empty;

        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
