using BlogApiTest.Application.DTOs.BlogPost;
using FluentValidation;

namespace BlogApiTest.Application.Validators
{
    public class CreateBlogPostDtoValidator : AbstractValidator<CreateBlogPostDto>
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp"];
        private const long MaxFileSizeInBytes = 10 * 1024 * 1024; // 10 MB

        public CreateBlogPostDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(100).WithMessage("Title must be 100 characters or fewer.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required.");

            When(x => x.Image != null, () =>
            {
                RuleFor(x => x.Image!.FileName)
                    .Must(fileName => AllowedExtensions.Any(ext => fileName.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
                    .WithMessage("Only image files (jpg, jpeg, png, gif, bmp, webp) are allowed.");

                RuleFor(x => x.Image!.Length)
                    .LessThanOrEqualTo(MaxFileSizeInBytes)
                    .WithMessage("Image size must be less than or equal to 10MB.");
            });
        }
    }
}
