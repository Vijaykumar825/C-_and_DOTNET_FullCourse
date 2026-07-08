using Moq;
using StudentService.Controllers;
using StudentService.Models;
using StudentService.Repositories;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace StudentService.Tests
{
    public class StudentControllerTests
    {
        private readonly Mock<IStudentRepository> _mockRepo;
        private readonly StudentController _controller;

        public StudentControllerTests()
        {
            _mockRepo = new Mock<IStudentRepository>();
            _controller = new StudentController(_mockRepo.Object);
        }

        [Fact]
        public async Task GetStudents_ReturnsOkResult_WithListOfStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { StudentId = 1, Name = "John Doe", Address = "123 Main St", BatchId = 1 },
                new Student { StudentId = 2, Name = "Jane Smith", Address = "456 Oak Ave", BatchId = 1 }
            };
            _mockRepo.Setup(repo => repo.GetAllStudentsAsync()).ReturnsAsync(students);

            // Act
            var result = await _controller.GetStudents();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedStudents = Assert.IsAssignableFrom<IEnumerable<Student>>(okResult.Value);
            Assert.Equal(2, returnedStudents.Count());
        }

        [Fact]
        public async Task GetStudent_ReturnsNotFound_WhenStudentDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetStudentByIdAsync(1)).ReturnsAsync((Student)null);

            // Act
            var result = await _controller.GetStudent(1);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task PostStudent_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var student = new Student { StudentId = 1, Name = "John Doe" };
            _mockRepo.Setup(repo => repo.AddStudentAsync(student)).ReturnsAsync(student);

            // Act
            var result = await _controller.PostStudent(student);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal("GetStudent", createdAtActionResult.ActionName);
        }
    }
}
