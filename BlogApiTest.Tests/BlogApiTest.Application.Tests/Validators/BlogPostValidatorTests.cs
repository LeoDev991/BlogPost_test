using BlogApiTest.Application.DTOs.BlogPost;
using BlogApiTest.Application.Validators;
using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace BlogApiTest.Tests.BlogApiTest.Application.Tests.Validators
{
    public class BlogPostDtoValidatorTests
    {
        private readonly CreateBlogPostDtoValidator _validator;

        public BlogPostDtoValidatorTests()
        {
            _validator = new CreateBlogPostDtoValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Title_Is_Empty()
        {
            var model = new CreateBlogPostDto { Title = "", Content = "Some content" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Title);
        }

        [Fact]
        public void Should_Have_Error_When_Title_Is_Too_Long()
        {
            var model = new CreateBlogPostDto
            {
                Title = new string('A', 101),
                Content = "Content"
            };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Title);
        }

        [Fact]
        public void Should_Have_Error_When_Content_Is_Empty()
        {
            var model = new CreateBlogPostDto { Title = "Test Title", Content = "" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Content);
        }

        [Fact]
        public void Should_Have_Error_When_Image_Has_Invalid_Extension()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("image.txt");
            fileMock.Setup(f => f.Length).Returns(1000);

            var model = new CreateBlogPostDto
            {
                Title = "Valid Title",
                Content = "Valid Content",
                Image = fileMock.Object
            };

            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor("Image.FileName");
        }

        [Fact]
        public void Should_Have_Error_When_Image_Too_Large()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("image.png");
            fileMock.Setup(f => f.Length).Returns(11 * 1024 * 1024); // 11MB

            var model = new CreateBlogPostDto
            {
                Title = "Valid Title",
                Content = "Valid Content",
                Image = fileMock.Object
            };

            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor("Image.Length");
        }

        [Fact]
        public void Should_Pass_Validation_When_Valid()
        {
            var fileMock = new Mock<IFormFile>();
            fileMock.Setup(f => f.FileName).Returns("image.jpg");
            fileMock.Setup(f => f.Length).Returns(1024 * 1024); // 1MB

            var model = new CreateBlogPostDto
            {
                Title = "Valid Title",
                Content = "Valid Content",
                Image = fileMock.Object
            };

            var result = _validator.TestValidate(model);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
