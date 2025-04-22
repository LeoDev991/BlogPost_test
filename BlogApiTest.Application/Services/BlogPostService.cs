using AutoMapper;
using BlogApiTest.Application.DTOs.BlogPost;
using BlogApiTest.Application.DTOs.Comment;
using BlogApiTest.Application.Interfaces;
using BlogApiTest.Domain.Entities;
using BlogApiTest.Domain.Interfaces;
using FluentValidation;

namespace BlogApiTest.Application.Services
{
    public class BlogPostService : IBlogPostService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateBlogPostDto> _blogPostValidator;
        private readonly IValidator<CreateCommentDto> _commentValidator;

        public BlogPostService(
            IUnitOfWork uow,
            IMapper mapper,
            IValidator<CreateBlogPostDto> blogPostValidator,
            IValidator<CreateCommentDto> commentValidator)
        {
            _uow = uow;
            _mapper = mapper;
            _blogPostValidator = blogPostValidator;
            _commentValidator = commentValidator;
        }

        public async Task<IEnumerable<BlogPostDto>> GetAllAsync()
        {
            var posts = await _uow.BlogPosts.GetAllAsync();
            return posts.Select(p => new BlogPostDto
            {
                Id = p.Id,
                Title = p.Title,
                CommentsCount = p.Comments.Count
            });
        }

        public async Task<BlogPostWithCommentsDto?> GetByIdAsync(Guid id)
        {
            var post = await _uow.BlogPosts.GetByIdAsync(id);
            if (post == null) return null;

            return new BlogPostWithCommentsDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                ImageUrl = post.ImageUrl,
                Comments = post.Comments.Select(c => c.Content).ToList()
            };
        }

        public async Task<Guid> CreateAsync(CreateBlogPostDto dto, string? imagePath = null)
        {
            var validationResult = await _blogPostValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var post = new BlogPost
            {
                Title = dto.Title,
                Content = dto.Content,
                ImageUrl = imagePath
            };

            await _uow.BlogPosts.AddAsync(post);
            await _uow.CommitAsync();

            return post.Id;
        }

        public async Task AddCommentAsync(Guid postId, CreateCommentDto dto)
        {
            var validationResult = await _commentValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var comment = new Comment
            {
                BlogPostId = postId,
                Content = dto.Content
            };

            await _uow.Comments.AddAsync(comment);
            await _uow.CommitAsync();
        }
    }
}
