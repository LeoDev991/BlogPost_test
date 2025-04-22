using BlogApiTest.Domain.Entities;

namespace BlogApiTest.Domain.Interfaces
{
    public interface ICommentRepository
    {
        public Task AddAsync(Comment comment);
    }
}
