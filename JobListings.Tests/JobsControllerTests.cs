using JobListings.API.Controllers;
using JobListings.Application.DTOs.Requests;
using JobListings.Application.DTOs.Responses;
using JobListings.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace JobListings.Tests
{
    public class JobsControllerTests
    {
        private readonly Mock<IJobService> _mockJobService;
        private readonly Mock<ILogger<JobsController>> _mockLogger;
        private readonly JobsController _controller;

        public JobsControllerTests()
        {
            _mockJobService = new Mock<IJobService>();
            _mockLogger = new Mock<ILogger<JobsController>>();
            _controller = new JobsController(_mockJobService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetJobs_ReturnsOkResult_WithJobs()
        {
            var filter = new JobFilterDto();
            var pagedResult = new PagedResult<JobDto>
            {
                TotalCount = 2,
                Items = new List<JobDto>
                {
                    new JobDto { Id = 1, Title = "Dev" },
                    new JobDto { Id = 2, Title = "QA" }
                }
            };
            
            _mockJobService.Setup(s => s.GetJobsAsync(filter)).ReturnsAsync(pagedResult);

            var result = await _controller.GetJobs(filter);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<PagedResult<JobDto>>(okResult.Value);
            Assert.Equal(2, returnValue.TotalCount);
        }

        [Fact]
        public async Task GetJob_ReturnsNotFound_WhenJobDoesNotExist()
        {
            _mockJobService.Setup(s => s.GetJobByIdAsync(It.IsAny<int>())).ReturnsAsync((JobDto)null);

            var result = await _controller.GetJob(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateJob_ReturnsBadRequest_WhenModelStateIsInvalid()
        {
            _controller.ModelState.AddModelError("Title", "Required");
            var dto = new CreateJobDto();

            var result = await _controller.CreateJob(dto);

            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
