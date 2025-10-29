using dl.api.DTOs.Category;
using dl.api.DTOs.Post;

namespace dl.api.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<PostDto>> GetAllPostsAsync();
        Task<PostDto> GetPostBySlugAsync(string slug);
        Task<PostDto> CreatePostAsync(PostCreateDto dto);
        Task<PostDto> UpdatePostAsync(int id, PostUpdateDto dto);
        Task<bool> DeletePostAsync(int id);

        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto);
    }
}
