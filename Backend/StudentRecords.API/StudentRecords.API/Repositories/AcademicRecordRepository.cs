
using Microsoft.EntityFrameworkCore;
using StudentRecords.API.Data;
using StudentRecords.API.Models;

namespace StudentRecords.API.Repositories
{
    public class AcademicRecordRepository : IAcademicRecordRepository
    {
        private readonly ApplicationDbContext _context;

        public AcademicRecordRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AcademicRecord>> GetAllAsync()
        {
            return await _context.AcademicRecords
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<AcademicRecord?> GetByIdAsync(int id)
        {
            return await _context.AcademicRecords
                .FirstOrDefaultAsync(r => r.RecordId == id);
        }

        public async Task<AcademicRecord> AddAsync(AcademicRecord record)
        {
            await _context.AcademicRecords.AddAsync(record);
            await _context.SaveChangesAsync();

            return record;
        }

        public async Task UpdateAsync(AcademicRecord record)
        {
            _context.AcademicRecords.Update(record);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(AcademicRecord record)
        {
            _context.AcademicRecords.Remove(record);
            await _context.SaveChangesAsync();
        }
    }
}
