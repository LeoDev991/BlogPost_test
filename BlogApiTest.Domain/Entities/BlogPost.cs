using BlogApiTest.Domain.Entities.Base;

namespace BlogApiTest.Domain.Entities
{
    public class BlogPost : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
