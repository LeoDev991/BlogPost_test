using System.Reflection;
using BlogApiTest.Application.DependencyInjection;
using BlogApiTest.Infrastructure.DependencyInjection;
using FluentValidation;

namespace BlogApiTest.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddValidatorsFromAssemblyContaining<BlogApiTest.Application.AssemblyReference>();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddApplicationServices();
            services.AddInfrastructureServices();

            services.AddAutoMapper(Assembly.GetExecutingAssembly(), typeof(BlogApiTest.Application.AssemblyReference).Assembly);

            return services;
        }
    }
}
