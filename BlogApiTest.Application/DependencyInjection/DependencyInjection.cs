using BlogApiTest.Application.DTOs.BlogPost;
using BlogApiTest.Application.DTOs.Comment;
using BlogApiTest.Application.Interfaces;
using BlogApiTest.Application.Services;
using BlogApiTest.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BlogApiTest.Application.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IBlogPostService, BlogPostService>();
            services.AddScoped<IValidator<CreateBlogPostDto>, CreateBlogPostDtoValidator>();
            services.AddScoped<IValidator<CreateCommentDto>, CreateCommentDtoValidator>();
            return services;
        }
    }
}
