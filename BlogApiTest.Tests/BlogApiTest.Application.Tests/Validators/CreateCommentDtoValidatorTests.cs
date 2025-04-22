using BlogApiTest.Application.DTOs.Comment;
using BlogApiTest.Application.Validators;
using FluentValidation.TestHelper;
using Xunit;

namespace BlogApiTest.Tests.BlogApiTest.Application.Tests.Validators
{
    public class CreateCommentDtoValidatorTests
    {
        private readonly CreateCommentDtoValidator _validator;

        public CreateCommentDtoValidatorTests()
        {
            _validator = new CreateCommentDtoValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Content_Is_Empty()
        {
            var model = new CreateCommentDto { Content = "" };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Content);
        }

        [Fact]
        public void Should_Have_Error_When_Content_Too_Long()
        {
            var model = new CreateCommentDto
            {
                Content = new string('A', 501)
            };
            var result = _validator.TestValidate(model);
            result.ShouldHaveValidationErrorFor(x => x.Content);
        }

        [Fact]
        public void Should_Pass_Validation_When_Valid()
        {
            var model = new CreateCommentDto
            {
                Content = "This is a valid comment"
            };
            var result = _validator.TestValidate(model);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}