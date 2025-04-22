using AutoMapper;
using BlogApiTest.Application.DTOs.BlogPost;
using BlogApiTest.Domain.Entities;

namespace BlogApiTest.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //CreateMap<BlogPost, BlogPostDto>()
            //    .ForMember(dest => dest.CommentCount, opt => opt.MapFrom(src => src.Comments.Count));

            //CreateMap<Comment, CommentDto>();

            //CreateMap<CreateBlogPostCommand, BlogPost>();
            //CreateMap<CreateCommentCommand, Comment>();
        }
    }
}
