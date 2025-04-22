namespace BlogApiTest.Application.DTOs.BlogPost
{
    public class BlogPostWithCommentsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public List<string> Comments { get; set; } = new();
    }
}
