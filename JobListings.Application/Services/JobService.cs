using JobListings.Application.DTOs.Requests;
using JobListings.Application.DTOs.Responses;
using JobListings.Application.Interfaces.Repositories;
using JobListings.Application.Interfaces.Services;
using JobListings.Domain.Entities;

using Microsoft.Extensions.Caching.Memory;

namespace JobListings.Application.Services
{
    public class JobService : IJobService
    {
        private readonly IJobCommandRepository _commandRepository;
        private readonly IJobQueryRepository _queryRepository;
        private readonly IMemoryCache _cache;

        public JobService(IJobCommandRepository commandRepository, IJobQueryRepository queryRepository, IMemoryCache cache)
        {
            _commandRepository = commandRepository;
            _queryRepository = queryRepository;
            _cache = cache;
        }

        public async Task<PagedResult<JobDto>> GetJobsAsync(JobFilterDto filter)
        {
            var cacheKey = $"jobs_{filter.PageNumber}_{filter.PageSize}_{filter.Location}_{filter.EmploymentType}_{filter.SearchTerm}_{filter.IsActive}_{filter.SortBy}_{filter.DateFrom}_{filter.DateTo}";

            if (!_cache.TryGetValue(cacheKey, out PagedResult<JobDto>? cachedResult))
            {
                cachedResult = await _queryRepository.GetJobsAsync(filter);
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromMinutes(5));

                _cache.Set(cacheKey, cachedResult, cacheEntryOptions);
            }

            return cachedResult!;
        }

        public async Task<JobDto?> GetJobByIdAsync(int id)
        {
            return await _queryRepository.GetJobByIdAsync(id);
        }

        public async Task<int> CreateJobAsync(CreateJobDto createJobDto)
        {
            var job = new Job
            {
                Title = createJobDto.Title,
                ShortDescription = createJobDto.ShortDescription,
                Location = createJobDto.Location,
                EmploymentType = createJobDto.EmploymentType,
                PublishedDate = createJobDto.PublishedDate,
                IsActive = createJobDto.IsActive
            };

            return await _commandRepository.AddAsync(job);
        }
    }
}
