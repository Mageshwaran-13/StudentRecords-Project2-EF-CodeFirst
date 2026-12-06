using Moq;
using StudentRecords.API.DTOs;
using StudentRecords.API.Models;
using StudentRecords.API.Repositories;
using StudentRecords.API.Services;
using Xunit;

namespace StudentRecords.API.Tests.Services;

public class AcademicRecordServiceTests
{
    private readonly Mock<IAcademicRecordRepository> _recordRepository = new();
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly AcademicRecordService _recordService;

    public AcademicRecordServiceTests()
    {
        _recordService = new AcademicRecordService(
            _recordRepository.Object,
            _userRepository.Object);
    }

    [Fact]
    public async Task GetAllAsync_AsStudent_ReturnsOnlyThatStudentsRecords()
    {
        // Arrange
        _recordRepository
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(new List<AcademicRecord>
            {
                new() { RecordId = 1, StudentId = 2, Subject = "Mathematics", Marks = 92.5m, Grade = "A+" },
                new() { RecordId = 2, StudentId = 3, Subject = "Physics", Marks = 85m, Grade = "A" },
                new() { RecordId = 3, StudentId = 2, Subject = "Computer Science", Marks = 88m, Grade = "A" }
            });

        // Act
        var results = await _recordService.GetAllAsync(2, "Student");

        // Assert
        Assert.Equal(2, results.Count);
        Assert.All(results, record => Assert.Equal(2, record.StudentId));
        Assert.Contains(results, record => record.RecordId == 1);
        Assert.Contains(results, record => record.RecordId == 3);
    }

    [Fact]
    public async Task CreateAsync_WithValidStudent_SavesAndReturnsRecord()
    {
        // Arrange
        _userRepository
            .Setup(repository => repository.GetByIdAsync(2))
            .ReturnsAsync(new User
            {
                UserId = 2,
                Name = "Test Student",
                Email = "student@example.com",
                Designation = "Student"
            });

        _recordRepository
            .Setup(repository => repository.AddAsync(It.IsAny<AcademicRecord>()))
            .ReturnsAsync((AcademicRecord record) =>
            {
                record.RecordId = 50;
                return record;
            });

        var request = new CreateAcademicRecordRequest
        {
            StudentId = 2,
            Subject = "Mathematics",
            Marks = 95m,
            Grade = "A+",
            Remarks = "Excellent"
        };

        // Act
        var result = await _recordService.CreateAsync(request);

        // Assert
        Assert.Equal(50, result.RecordId);
        Assert.Equal(2, result.StudentId);
        Assert.Equal("Mathematics", result.Subject);
        Assert.Equal(95m, result.Marks);
        _recordRepository.Verify(repository => repository.AddAsync(
            It.Is<AcademicRecord>(record =>
                record.StudentId == 2 &&
                record.Subject == "Mathematics" &&
                record.Marks == 95m)), Times.Once);
    }
}
