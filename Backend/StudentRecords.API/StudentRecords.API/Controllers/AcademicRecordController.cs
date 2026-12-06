using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRecords.API.DTOs;
using StudentRecords.API.Services;
using System.Security.Claims;

namespace StudentRecords.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AcademicRecordsController : ControllerBase
    {
        private readonly IAcademicRecordService _recordService;

        public AcademicRecordsController(
            IAcademicRecordService recordService)
        {
            _recordService = recordService;
        }

        // GET: api/AcademicRecords
        // Students see only their own records.
        // Teachers can see all records.
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var designation = User.FindFirstValue(ClaimTypes.Role)!;

            var records = await _recordService.GetAllAsync(
                userId, designation);

            return Ok(records);
        }

        // GET: api/AcademicRecords/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var designation = User.FindFirstValue(ClaimTypes.Role)!;

            var record = await _recordService.GetByIdAsync(
                id, userId, designation);

            if (record == null)
                return NotFound(new { message = "Record not found." });

            return Ok(record);
        }

        // POST: api/AcademicRecords
        // Only Teachers can create records.
        [HttpPost]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Create(
            CreateAcademicRecordRequest request)
        {
            try
            {
                var record = await _recordService.CreateAsync(request);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = record.RecordId },
                    record);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/AcademicRecords/5
        // Only Teachers can update records.
        [HttpPut("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Update(
            int id, UpdateAcademicRecordRequest request)
        {
            var record = await _recordService.UpdateAsync(id, request);

            if (record == null)
                return NotFound(new { message = "Record not found." });

            return Ok(record);
        }

        // DELETE: api/AcademicRecords/5
        // Only Teachers can delete records.
        [HttpDelete("{id}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _recordService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Record not found." });

            return Ok(new { message = "Record deleted successfully." });
        }
    }
}