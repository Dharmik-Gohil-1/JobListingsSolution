using JobListings.Application.Interfaces.Repositories;
using JobListings.Domain.Entities;
using JobListings.Infrastructure.Data;

namespace JobListings.Infrastructure.Repositories.Commands
{
    public class JobCommandRepository : IJobCommandRepository
    {
        private readonly JobDbContext _dbContext;

        public JobCommandRepository(JobDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Job job)
        {
            _dbContext.Jobs.Add(job);
            await _dbContext.SaveChangesAsync();
            return job.Id;
        }

        public async Task UpdateAsync(Job job)
        {
            _dbContext.Jobs.Update(job);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var job = await _dbContext.Jobs.FindAsync(id);
            if (job != null)
            {
                _dbContext.Jobs.Remove(job);
                await _dbContext.SaveChangesAsync();
            }
        }
    }
}
