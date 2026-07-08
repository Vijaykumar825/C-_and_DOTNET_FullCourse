using Xunit;
using BatchService.Models;
using BatchService.Repositories;
using BatchService.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace BatchService.Tests
{
    public class BatchRepositoryTests
    {
        private DbContextOptions<BatchDbContext> GetOptions(string dbName)
        {
            return new DbContextOptionsBuilder<BatchDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
        }

        [Fact]
        public async Task AddBatchAsync_ShouldStoreBatch()
        {
            // Arrange
            var options = GetOptions("AddBatch_DB");
            var batch = new Batch { BatchId = 1, BatchName = "Batch A", CourseID = 1, StartDate = System.DateTime.Now };

            using (var context = new BatchDbContext(options))
            {
                var repo = new BatchRepository(context);

                // Act
                await repo.AddBatchAsync(batch);
            }

            // Assert
            using (var context = new BatchDbContext(options))
            {
                var result = await context.Batches.FindAsync(1);
                Assert.NotNull(result);
                Assert.Equal("Batch A", result.BatchName);
            }
        }
    }
}
