using JobListings.Application.DTOs.Requests;
using JobListings.Application.DTOs.Responses;

namespace JobListings.Application.Interfaces.Services
{
    public interface IJobService
    {
        Task<PagedResult<JobDto>> GetJobsAsync(JobFilterDto filter);
        Task<JobDto?> GetJobByIdAsync(int id);
        Task<int> CreateJobAsync(CreateJobDto createJobDto);
    }
}
