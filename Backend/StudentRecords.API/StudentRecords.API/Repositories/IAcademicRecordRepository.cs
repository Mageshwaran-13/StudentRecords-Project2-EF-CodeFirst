
using StudentRecords.API.Models;

namespace StudentRecords.API.Repositories
{
    public interface IAcademicRecordRepository
    {
        Task<List<AcademicRecord>> GetAllAsync();

        Task<AcademicRecord?> GetByIdAsync(int id);

        Task<AcademicRecord> AddAsync(AcademicRecord record);

        Task UpdateAsync(AcademicRecord record);

        Task DeleteAsync(AcademicRecord record);
    }
}
