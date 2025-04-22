using BlogApiTest.Domain.Interfaces;
using BlogApiTest.Infrastructure.Repositories;

namespace BlogApiTest.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BlogDbContext _context;

        private IBlogPostRepository? _blogPostRepository;
        private ICommentRepository? _commentRepository;

        public UnitOfWork(BlogDbContext context)
        {
            _context = context;
        }

        public IBlogPostRepository BlogPosts =>
            _blogPostRepository ??= new BlogPostRepository(_context);

        public ICommentRepository Comments =>
            _commentRepository ??= new CommentRepository(_context);

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
