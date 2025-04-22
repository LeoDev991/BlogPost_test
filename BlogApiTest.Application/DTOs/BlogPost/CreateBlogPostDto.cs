using Microsoft.AspNetCore.Http;

namespace BlogApiTest.Application.DTOs.BlogPost
{
    public class CreateBlogPostDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }
    }
}
