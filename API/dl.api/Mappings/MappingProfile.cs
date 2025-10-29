using AutoMapper;
using dl.api.DTOs.Category;
using dl.api.DTOs.Comment;
using dl.api.DTOs.Post;
using dl.api.DTOs.User;
using dl.api.Models;

namespace dl.api.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Post, PostDto>()
                .ForMember(dest => dest.CategoryName,
                           opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(dest => dest.CommentCount,
                           opt => opt.MapFrom(src => src.Comments.Count));

            CreateMap<PostCreateDto, Post>()
                .ForMember(dest => dest.Slug, opt => opt.Ignore()) 
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<PostUpdateDto, Post>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()); // Preserve original creation date


            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryCreateDto, Category>();

            CreateMap<Comment, CommentDto>();
            CreateMap<CommentCreateDto, Comment>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            CreateMap<User, UserDto>();
            CreateMap<UserRegisterDto, User>();
        }
    }
}
