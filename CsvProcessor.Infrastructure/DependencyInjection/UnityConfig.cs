using CsvProcessor.Application.Interfaces;
using CsvProcessor.Domain.Interfaces;
using CsvProcessor.Infrastructure.Data;
using CsvProcessor.Infrastructure.Repositories;
using CsvProcessor.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Unity;
using Unity.Microsoft.DependencyInjection;

namespace CsvProcessor.Infrastructure.DependencyInjection
{
    public static class UnityConfig
    {
        public static IUnityContainer RegisterServices(IUnityContainer container, IConfiguration configuration)
        {
            // Register repositories
            container.RegisterType<IUserRepository, UserRepository>();
            container.RegisterType<IFileProcessingJobRepository, FileProcessingJobRepository>();
            container.RegisterType<ICsvRecordRepository, CsvRecordRepository>();

            // Register services
            container.RegisterType<IPasswordHasher, PasswordHasher>();
            container.RegisterType<IAuthService, AuthService>();
            container.RegisterType<IFileProcessingService, FileProcessingService>();

            return container;
        }

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Add DbContext
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Register repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFileProcessingJobRepository, FileProcessingJobRepository>();
            services.AddScoped<ICsvRecordRepository, CsvRecordRepository>();

            // Register services
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IFileProcessingService, FileProcessingService>();

            return services;
        }
    }
}
