using AutoMapper;
using BlogApiTest.Application.DTOs.BlogPost;
using BlogApiTest.Application.DTOs.Comment;
using BlogApiTest.Application.Mappings;
using BlogApiTest.Application.Services;
using BlogApiTest.Domain.Entities;
using BlogApiTest.Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using Xunit;

namespace BlogApiTest.Tests.BlogApiTest.Application.Tests.Services;

public class BlogPostServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock;
    private readonly Mock<IBlogPostRepository> _blogPostRepoMock;
    private readonly Mock<ICommentRepository> _commentRepoMock;
    private readonly Mock<IValidator<CreateBlogPostDto>> _blogPostValidator;
    private readonly Mock<IValidator<CreateCommentDto>> _commentValidator;
    private readonly IMapper _mapper;
    private readonly BlogPostService _service;

    public BlogPostServiceTests()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _blogPostRepoMock = new Mock<IBlogPostRepository>();
        _commentRepoMock = new Mock<ICommentRepository>();

        _uowMock.SetupGet(x => x.BlogPosts).Returns(_blogPostRepoMock.Object);
        _uowMock.SetupGet(x => x.Comments).Returns(_commentRepoMock.Object);

        _blogPostValidator = new Mock<IValidator<CreateBlogPostDto>>();
        _commentValidator = new Mock<IValidator<CreateCommentDto>>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();

        _service = new BlogPostService(_uowMock.Object, _mapper, _blogPostValidator.Object, _commentValidator.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnMappedDtos()
    {
        // Arrange
        var posts = new List<BlogPost>
        {
            new() { Id = Guid.NewGuid(), Title = "Test", Comments = new List<Comment> { new() { Content = "C1" } } },
            new() { Id = Guid.NewGuid(), Title = "Test2", Comments = new List<Comment>() }
        };

        _blogPostRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(posts);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.First().CommentsCount.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ShouldReturnNull()
    {
        _blogPostRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((BlogPost?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByIdAsync_WhenFound_ShouldReturnDto()
    {
        var id = Guid.NewGuid();
        var post = new BlogPost
        {
            Id = id,
            Title = "Test",
            Content = "Content",
            ImageUrl = "/img.jpg",
            Comments = new List<Comment> { new() { Content = "Nice" } }
        };

        _blogPostRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(post);

        var result = await _service.GetByIdAsync(id);

        result.Should().NotBeNull();
        result!.Comments.Should().ContainSingle().Which.Should().Be("Nice");
    }

    [Fact]
    public async Task CreateAsync_ShouldCallAddAndCommit()
    {
        var dto = new CreateBlogPostDto { Title = "T", Content = "C" };
        BlogPost? addedPost = null;

        _blogPostValidator.Setup(v => v.ValidateAsync(dto, default))
        .ReturnsAsync(new ValidationResult());

        _blogPostRepoMock.Setup(r => r.AddAsync(It.IsAny<BlogPost>()))
            .Callback<BlogPost>(p => addedPost = p)
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.CommitAsync()).ReturnsAsync(1);

        var result = await _service.CreateAsync(dto, "/img.jpg");

        result.Should().NotBeEmpty();
        addedPost!.Title.Should().Be("T");
        addedPost.ImageUrl.Should().Be("/img.jpg");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowValidationException_WhenValidationFails()
    {
        // Arrange
        var dto = new CreateBlogPostDto { Title = "", Content = "" };

        var failures = new List<ValidationFailure>
            {
                new("Title", "Title is required."),
                new("Content", "Content is required.")
            };

        var validationResult = new ValidationResult(failures);

        _blogPostValidator
            .Setup(v => v.ValidateAsync(dto, default))
            .ReturnsAsync(validationResult);

        // Act
        Func<Task> act = async () => await _service.CreateAsync(dto);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Title is required.*")
            .WithMessage("*Content is required.*");
    }

    [Fact]
    public async Task AddCommentAsync_ShouldCallAddAndCommit()
    {
        var postId = Guid.NewGuid();
        var dto = new CreateCommentDto { Content = "Comment" };
        Comment? addedComment = null;

        _commentValidator.Setup(v => v.ValidateAsync(dto, default))
        .ReturnsAsync(new ValidationResult());

        _commentRepoMock.Setup(r => r.AddAsync(It.IsAny<Comment>()))
            .Callback<Comment>(c => addedComment = c)
            .Returns(Task.CompletedTask);

        _uowMock.Setup(u => u.CommitAsync()).ReturnsAsync(1);

        await _service.AddCommentAsync(postId, dto);

        addedComment.Should().NotBeNull();
        addedComment!.BlogPostId.Should().Be(postId);
        addedComment.Content.Should().Be("Comment");
    }

    [Fact]
    public async Task AddCommentAsync_ShouldThrowValidationException_WhenValidationFails()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var dto = new CreateCommentDto { Content = "" };

        var validationFailure = new ValidationFailure("Content", "Comment content is required.");
        var validationResult = new ValidationResult([validationFailure]);

        _commentValidator
            .Setup(v => v.ValidateAsync(dto, default))
            .ReturnsAsync(validationResult);

        // Act
        Func<Task> act = async () => await _service.AddCommentAsync(postId, dto);

        // Assert
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Comment content is required.*");
    }
}
