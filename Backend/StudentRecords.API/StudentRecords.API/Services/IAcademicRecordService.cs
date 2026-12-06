
using StudentRecords.API.DTOs;

namespace StudentRecords.API.Services
{
    public interface IAcademicRecordService
    {
        Task<List<AcademicRecordDto>> GetAllAsync(
            int userId, string designation);

        Task<AcademicRecordDto?> GetByIdAsync(
            int id, int userId, string designation);

        Task<AcademicRecordDto> CreateAsync(
            CreateAcademicRecordRequest request);

        Task<AcademicRecordDto?> UpdateAsync(
            int id, UpdateAcademicRecordRequest request);

        Task<bool> DeleteAsync(int id);
    }
}
