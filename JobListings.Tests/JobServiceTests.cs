using JobListings.Application.DTOs.Requests;
using JobListings.Application.DTOs.Responses;
using JobListings.Application.Interfaces.Repositories;
using JobListings.Application.Services;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace JobListings.Tests
{
    public class JobServiceTests
    {
        private readonly Mock<IJobCommandRepository> _mockCommandRepo;
        private readonly Mock<IJobQueryRepository> _mockQueryRepo;
        private readonly IMemoryCache _cache;
        private readonly JobService _jobService;

        public JobServiceTests()
        {
            _mockCommandRepo = new Mock<IJobCommandRepository>();
            _mockQueryRepo = new Mock<IJobQueryRepository>();
            _cache = new MemoryCache(new MemoryCacheOptions());
            
            _jobService = new JobService(_mockCommandRepo.Object, _mockQueryRepo.Object, _cache);
        }

        [Fact]
        public async Task GetJobsAsync_CachesAndReturnsResult()
        {
            var filter = new JobFilterDto { PageNumber = 1, PageSize = 10 };
            var expectedResult = new PagedResult<JobDto>
            {
                TotalCount = 1,
                Items = new List<JobDto> { new JobDto { Id = 1, Title = "Software Engineer" } }
            };

            _mockQueryRepo.Setup(repo => repo.GetJobsAsync(filter)).ReturnsAsync(expectedResult);

            var result1 = await _jobService.GetJobsAsync(filter);
            
            var result2 = await _jobService.GetJobsAsync(filter);

            Assert.NotNull(result1);
            Assert.Equal(expectedResult.TotalCount, result1.TotalCount);
            
            _mockQueryRepo.Verify(repo => repo.GetJobsAsync(filter), Times.Once);
        }

        [Fact]
        public async Task GetJobByIdAsync_ReturnsJob_WhenFound()
        {
            var jobId = 1;
            var expectedJob = new JobDto { Id = jobId, Title = "Manager" };
            _mockQueryRepo.Setup(repo => repo.GetJobByIdAsync(jobId)).ReturnsAsync(expectedJob);

            var result = await _jobService.GetJobByIdAsync(jobId);

            Assert.NotNull(result);
            Assert.Equal(expectedJob.Title, result.Title);
        }
    }
}
