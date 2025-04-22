using BlogApiTest.Domain.Entities.Base;

namespace BlogApiTest.Domain.Entities
{
    public class Comment : BaseEntity
    {
        public string Content { get; set; } = string.Empty;

        public Guid BlogPostId { get; set; }
        public BlogPost? BlogPost { get; set; }
    }
}
