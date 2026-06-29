using JobListings.API.Middlewares;
using JobListings.Application.Interfaces.Services;
using JobListings.Application.Services;
using JobListings.Domain.Entities;
using JobListings.Infrastructure.Data;
using JobListings.Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Infrastructure & Application services
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddScoped<IJobService, JobService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<JobDbContext>();
        context.Database.Migrate();

        if (!context.Jobs.Any())
        {
            context.Jobs.AddRange(
                new Job { Title = "Senior .NET Developer", ShortDescription = "Looking for an experienced .NET dev.", Location = "Remote", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-2) },
                new Job { Title = "Frontend Engineer", ShortDescription = "Vue.js and React expertise required.", Location = "New York", EmploymentType = "Contract", PublishedDate = DateTime.UtcNow.AddDays(-5) },
                new Job { Title = "Umbraco Specialist", ShortDescription = "Build awesome CMS solutions.", Location = "London", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-1) },
                new Job { Title = "Backend Developer", ShortDescription = "Node.js and Express experience.", Location = "San Francisco", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-3) },
                new Job { Title = "DevOps Engineer", ShortDescription = "AWS and Kubernetes focus.", Location = "Remote", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-6) },
                new Job { Title = "UX Designer", ShortDescription = "Create beautiful user interfaces.", Location = "New York", EmploymentType = "Part-time", PublishedDate = DateTime.UtcNow.AddDays(-4) },
                new Job { Title = "Product Manager", ShortDescription = "Lead product strategy and execution.", Location = "London", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-7) },
                new Job { Title = "QA Engineer", ShortDescription = "Automated and manual testing.", Location = "Remote", EmploymentType = "Contract", PublishedDate = DateTime.UtcNow.AddDays(-2) },
                new Job { Title = "Data Scientist", ShortDescription = "Machine learning and data analysis.", Location = "San Francisco", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-8) },
                new Job { Title = "Marketing Specialist", ShortDescription = "Digital marketing campaigns.", Location = "New York", EmploymentType = "Part-time", PublishedDate = DateTime.UtcNow.AddDays(-1) },
                new Job { Title = "Sales Representative", ShortDescription = "B2B sales and lead generation.", Location = "London", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-5) },
                new Job { Title = "Technical Writer", ShortDescription = "Documentation and API guides.", Location = "Remote", EmploymentType = "Contract", PublishedDate = DateTime.UtcNow.AddDays(-3) },
                new Job { Title = "Security Analyst", ShortDescription = "Information security and compliance.", Location = "San Francisco", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-9) },
                new Job { Title = "HR Manager", ShortDescription = "Recruitment and employee relations.", Location = "New York", EmploymentType = "Full-time", PublishedDate = DateTime.UtcNow.AddDays(-4) },
                new Job { Title = "Customer Support", ShortDescription = "Help customers resolve issues.", Location = "Remote", EmploymentType = "Part-time", PublishedDate = DateTime.UtcNow.AddDays(-2) }
            );
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

app.Run();
