
namespace StudentRecords.API.DTOs
{
    public class AuthResponse
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;
    }
}
