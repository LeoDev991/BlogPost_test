using BlogApiTest.Domain.Interfaces;
using BlogApiTest.Infrastructure.Persistence;
using BlogApiTest.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BlogApiTest.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddDbContext<BlogDbContext>(options =>
                options.UseInMemoryDatabase("BlogDb"));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IBlogPostRepository, BlogPostRepository>();
            services.AddScoped<ICommentRepository, CommentRepository>();

            return services;
        }
    }
}
