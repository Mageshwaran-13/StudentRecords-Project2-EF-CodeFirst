
using StudentRecords.API.DTOs;
using StudentRecords.API.Models;
using StudentRecords.API.Repositories;

namespace StudentRecords.API.Services
{
    public class AcademicRecordService : IAcademicRecordService
    {
        private readonly IAcademicRecordRepository _recordRepository;
        private readonly IUserRepository _userRepository;

        public AcademicRecordService(
            IAcademicRecordRepository recordRepository,
            IUserRepository userRepository)
        {
            _recordRepository = recordRepository;
            _userRepository = userRepository;
        }

        public async Task<List<AcademicRecordDto>> GetAllAsync(
            int userId, string designation)
        {
            var records = await _recordRepository.GetAllAsync();

            if (designation == "Student")
            {
                records = records
                    .Where(r => r.StudentId == userId)
                    .ToList();
            }

            return records.Select(MapToDto).ToList();
        }

        public async Task<AcademicRecordDto?> GetByIdAsync(
            int id, int userId, string designation)
        {
            var record = await _recordRepository.GetByIdAsync(id);

            if (record == null)
                return null;

            if (designation == "Student" &&
                record.StudentId != userId)
            {
                return null;
            }

            return MapToDto(record);
        }

        public async Task<AcademicRecordDto> CreateAsync(
            CreateAcademicRecordRequest request)
        {
            var student = await _userRepository.GetByIdAsync(
                request.StudentId);

            if (student == null || student.Designation != "Student")
            {
                throw new InvalidOperationException(
                    "The specified Student does not exist.");
            }

            var record = new AcademicRecord
            {
                StudentId = request.StudentId,
                Subject = request.Subject,
                Marks = request.Marks,
                Grade = request.Grade,
                Remarks = request.Remarks,
                CreatedAt = DateTime.UtcNow
            };

            var createdRecord = await _recordRepository.AddAsync(record);

            return MapToDto(createdRecord);
        }

        public async Task<AcademicRecordDto?> UpdateAsync(
            int id, UpdateAcademicRecordRequest request)
        {
            var record = await _recordRepository.GetByIdAsync(id);

            if (record == null)
                return null;

            record.Subject = request.Subject;
            record.Marks = request.Marks;
            record.Grade = request.Grade;
            record.Remarks = request.Remarks;

            await _recordRepository.UpdateAsync(record);

            return MapToDto(record);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var record = await _recordRepository.GetByIdAsync(id);

            if (record == null)
                return false;

            await _recordRepository.DeleteAsync(record);

            return true;
        }

        private static AcademicRecordDto MapToDto(
            AcademicRecord record)
        {
            return new AcademicRecordDto
            {
                RecordId = record.RecordId,
                StudentId = record.StudentId,
                Subject = record.Subject,
                Marks = record.Marks,
                Grade = record.Grade,
                Remarks = record.Remarks,
                CreatedAt = record.CreatedAt
            };
        }
    }
}
