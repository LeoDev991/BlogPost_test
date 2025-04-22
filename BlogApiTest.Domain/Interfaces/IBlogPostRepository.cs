using BlogApiTest.Domain.Entities;

namespace BlogApiTest.Domain.Interfaces
{
    public interface IBlogPostRepository
    {
        Task<IEnumerable<BlogPost>> GetAllAsync();
        Task<BlogPost?> GetByIdAsync(Guid id);
        Task AddAsync(BlogPost post);
    }
}
