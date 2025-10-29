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
        Task<CategoryDto> GetCategoryByIdAsync(int id);
        Task<CategoryDto> UpdateCategoryAsync(int id, CategoryUpdateDto dto);
        Task<bool> DeleteCategoryAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto);
    }
}
