namespace BlogApiTest.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBlogPostRepository BlogPosts { get; }
        ICommentRepository Comments { get; }
        Task<int> CommitAsync();
    }
}
