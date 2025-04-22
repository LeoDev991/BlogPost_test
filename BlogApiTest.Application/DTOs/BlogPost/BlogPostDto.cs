namespace BlogApiTest.Application.DTOs.BlogPost
{
    public class BlogPostDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CommentsCount { get; set; }
    }
}
