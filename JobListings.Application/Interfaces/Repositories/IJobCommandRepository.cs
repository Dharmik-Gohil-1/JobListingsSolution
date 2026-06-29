using JobListings.Domain.Entities;

namespace JobListings.Application.Interfaces.Repositories
{
    public interface IJobCommandRepository
    {
        Task<int> AddAsync(Job job);
        Task UpdateAsync(Job job);
        Task DeleteAsync(int id);
    }
}
