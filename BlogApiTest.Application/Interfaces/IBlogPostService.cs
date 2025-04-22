using BlogApiTest.Application.DTOs.BlogPost;
using BlogApiTest.Application.DTOs.Comment;

namespace BlogApiTest.Application.Interfaces
{
    public interface IBlogPostService
    {
        Task<IEnumerable<BlogPostDto>> GetAllAsync();
        Task<BlogPostWithCommentsDto?> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CreateBlogPostDto dto, string? imagePath = null);
        Task AddCommentAsync(Guid postId, CreateCommentDto dto);
    }
}
