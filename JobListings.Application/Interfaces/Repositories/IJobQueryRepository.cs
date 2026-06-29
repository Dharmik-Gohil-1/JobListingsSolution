using JobListings.Application.DTOs.Requests;
using JobListings.Application.DTOs.Responses;

namespace JobListings.Application.Interfaces.Repositories
{
    public interface IJobQueryRepository
    {
        Task<PagedResult<JobDto>> GetJobsAsync(JobFilterDto filter);
        Task<JobDto?> GetJobByIdAsync(int id);
    }
}
