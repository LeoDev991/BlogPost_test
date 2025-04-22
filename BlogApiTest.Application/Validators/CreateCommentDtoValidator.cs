using BlogApiTest.Application.DTOs.Comment;
using FluentValidation;

namespace BlogApiTest.Application.Validators
{
    public class CreateCommentDtoValidator : AbstractValidator<CreateCommentDto>
    {
        public CreateCommentDtoValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Comment content is required.")
                .MaximumLength(500).WithMessage("Comment must be 500 characters or fewer.");
        }
    }
}
