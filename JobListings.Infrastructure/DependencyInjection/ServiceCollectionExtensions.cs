using JobListings.Application.Interfaces.Repositories;
using JobListings.Infrastructure.Dapper;
using JobListings.Infrastructure.Data;
using JobListings.Infrastructure.Repositories.Commands;
using JobListings.Infrastructure.Repositories.Queries;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JobListings.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<JobDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddSingleton<DapperContext>();

            services.AddScoped<IJobCommandRepository, JobCommandRepository>();
            services.AddScoped<IJobQueryRepository, JobQueryRepository>();

            services.AddMemoryCache();

            return services;
        }
    }
}
