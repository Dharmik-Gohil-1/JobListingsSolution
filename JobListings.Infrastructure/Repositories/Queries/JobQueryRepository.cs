using Dapper;
using JobListings.Application.DTOs.Requests;
using JobListings.Application.DTOs.Responses;
using JobListings.Application.Interfaces.Repositories;
using JobListings.Infrastructure.Dapper;

namespace JobListings.Infrastructure.Repositories.Queries
{
    public class JobQueryRepository : IJobQueryRepository
    {
        private readonly DapperContext _context;

        public JobQueryRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<JobDto>> GetJobsAsync(JobFilterDto filter)
        {
            using var connection = _context.CreateConnection();
            
            var baseSql = @"
                FROM Jobs 
                WHERE 1=1";

            var parameters = new DynamicParameters();

            if (filter.IsActive.HasValue)
            {
                baseSql += " AND IsActive = @IsActive";
                parameters.Add("IsActive", filter.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Location))
            {
                baseSql += " AND Location = @Location";
                parameters.Add("Location", filter.Location);
            }

            if (!string.IsNullOrWhiteSpace(filter.EmploymentType))
            {
                baseSql += " AND EmploymentType = @EmploymentType";
                parameters.Add("EmploymentType", filter.EmploymentType);
            }

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                baseSql += " AND (Title LIKE @SearchTerm OR ShortDescription LIKE @SearchTerm)";
                parameters.Add("SearchTerm", $"%{filter.SearchTerm}%");
            }

            if (filter.DateFrom.HasValue)
            {
                baseSql += " AND PublishedDate >= @DateFrom";
                parameters.Add("DateFrom", filter.DateFrom.Value);
            }

            if (filter.DateTo.HasValue)
            {
                baseSql += " AND PublishedDate <= @DateTo";
                parameters.Add("DateTo", filter.DateTo.Value);
            }

            var orderSql = " ORDER BY PublishedDate DESC"; 
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                if (filter.SortBy.Equals("PublishedDateAsc", StringComparison.OrdinalIgnoreCase))
                {
                    orderSql = " ORDER BY PublishedDate ASC";
                }
            }

            var countSql = $"SELECT COUNT(Id) {baseSql}";
            
            var offset = (filter.PageNumber - 1) * filter.PageSize;
            var dataSql = $@"
                SELECT Id, Title, ShortDescription, Location, EmploymentType, PublishedDate, IsActive 
                {baseSql}
                {orderSql}
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            parameters.Add("Offset", offset);
            parameters.Add("PageSize", filter.PageSize);

            var sql = $"{countSql}; {dataSql};";

            using var multi = await connection.QueryMultipleAsync(sql, parameters);
            var totalCount = await multi.ReadFirstAsync<int>();
            var items = await multi.ReadAsync<JobDto>();

            return new PagedResult<JobDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public async Task<JobDto?> GetJobByIdAsync(int id)
        {
            using var connection = _context.CreateConnection();
            var sql = @"
                SELECT Id, Title, ShortDescription, Location, EmploymentType, PublishedDate, IsActive 
                FROM Jobs 
                WHERE Id = @Id";

            return await connection.QuerySingleOrDefaultAsync<JobDto>(sql, new { Id = id });
        }
    }
}
