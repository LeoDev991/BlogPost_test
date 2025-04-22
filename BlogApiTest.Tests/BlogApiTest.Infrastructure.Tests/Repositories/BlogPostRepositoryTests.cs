using BlogApiTest.Domain.Entities;
using BlogApiTest.Infrastructure.Persistence;
using BlogApiTest.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BlogApiTest.Tests.BlogApiTest.Infrastructure.Tests.Repositories
{
    public class BlogPostRepositoryTests
    {
        private readonly BlogDbContext _context;
        private readonly BlogPostRepository _repository;

        public BlogPostRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<BlogDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new BlogDbContext(options);
            _repository = new BlogPostRepository(_context);
        }

        [Fact]
        public async Task AddAsync_ShouldAddBlogPost()
        {
            var post = new BlogPost { Title = "Test Post", Content = "Some content" };

            await _repository.AddAsync(post);

            var saved = await _context.BlogPosts.FirstOrDefaultAsync();
            saved.Should().NotBeNull();
            saved!.Title.Should().Be("Test Post");
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllWithComments()
        {
            var post = new BlogPost
            {
                Title = "Post with comments",
                Content = "Test content",
                Comments = new List<Comment>
                {
                    new() { Content = "Comment 1" },
                    new() { Content = "Comment 2" }
                }
            };

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();

            var result = await _repository.GetAllAsync();

            result.Should().HaveCount(1);
            result.First().Comments.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnCorrectBlogPost()
        {
            var post = new BlogPost
            {
                Title = "GetById post",
                Content = "Content",
                Comments = new List<Comment>
                {
                    new() { Content = "Hello" }
                }
            };

            _context.BlogPosts.Add(post);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdAsync(post.Id);

            result.Should().NotBeNull();
            result!.Title.Should().Be("GetById post");
            result.Comments.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            var result = await _repository.GetByIdAsync(Guid.NewGuid());

            result.Should().BeNull();
        }
    }
}
