using Xunit;
using Moq;
using CourseService.Models;
using CourseService.Repositories;
using CourseService.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CourseService.Tests
{
    public class CourseRepositoryTests
    {
        private DbContextOptions<CourseDbContext> GetOptions(string dbName)
        {
            return new DbContextOptionsBuilder<CourseDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
        }

        [Fact]
        public async Task GetAllCoursesAsync_ShouldReturnAllCourses()
        {
            // Arrange
            var options = GetOptions("GetAllCoursesAsync_DB");
            using (var context = new CourseDbContext(options))
            {
                context.Courses.Add(new Course { CourseId = 1, CourseName = "DotNet", Duration = 12, Details = "Core" });
                context.Courses.Add(new Course { CourseId = 2, CourseName = "Java", Duration = 10, Details = "Spring" });
                await context.SaveChangesAsync();
            }

            using (var context = new CourseDbContext(options))
            {
                var repo = new CourseRepository(context);

                // Act
                var results = await repo.GetAllCoursesAsync();

                // Assert
                Assert.Equal(2, ((List<Course>)results).Count);
            }
        }

        [Fact]
        public async Task AddCourseAsync_ShouldAddCourseCorrectly()
        {
            // Arrange
            var options = GetOptions("AddCourseAsync_DB");
            var newCourse = new Course { CourseId = 3, CourseName = "Python", Duration = 8, Details = "AI" };

            using (var context = new CourseDbContext(options))
            {
                var repo = new CourseRepository(context);

                // Act
                await repo.AddCourseAsync(newCourse);
            }

            // Assert
            using (var context = new CourseDbContext(options))
            {
                var course = await context.Courses.FindAsync(3);
                Assert.NotNull(course);
                Assert.Equal("Python", course.CourseName);
            }
        }
    }
}
