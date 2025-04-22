using BlogApiTest.Domain.Entities;
using BlogApiTest.Domain.Interfaces;
using BlogApiTest.Infrastructure.Persistence;

namespace BlogApiTest.Infrastructure.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly BlogDbContext _context;

        public CommentRepository(BlogDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
        }
    }
}
