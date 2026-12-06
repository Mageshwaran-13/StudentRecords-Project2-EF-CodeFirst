
using StudentRecords.API.Models;

namespace StudentRecords.API.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);

        Task<User?> GetByEmailAsync(string email);

        Task<User> AddAsync(User user);

        Task<bool> EmailExistsAsync(string email);
    }
}
