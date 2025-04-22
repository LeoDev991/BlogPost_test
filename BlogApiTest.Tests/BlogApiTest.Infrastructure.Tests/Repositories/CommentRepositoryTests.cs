using BlogApiTest.Domain.Entities;
using BlogApiTest.Infrastructure.Persistence;
using BlogApiTest.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BlogApiTest.Tests.BlogApiTest.Infrastructure.Tests.Repositories
{
    public class CommentRepositoryTests
    {
        private readonly BlogDbContext _context;
        private readonly CommentRepository _repository;

        public CommentRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<BlogDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new BlogDbContext(options);
            _repository = new CommentRepository(_context);
        }

        [Fact]
        public async Task AddAsync_ShouldAddComment()
        {
            // Arrange
            var comment = new Comment
            {
                BlogPostId = Guid.NewGuid(),
                Content = "Test comment content"
            };

            // Act
            await _repository.AddAsync(comment);

            // Assert
            var saved = await _context.Comments.FirstOrDefaultAsync();
            saved.Should().NotBeNull();
            saved!.Content.Should().Be("Test comment content");
            saved.BlogPostId.Should().Be(comment.BlogPostId);
        }
    }
}
