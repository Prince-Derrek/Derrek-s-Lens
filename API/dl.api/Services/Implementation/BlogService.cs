using AutoMapper;
using dl.api.DTOs.Category;
using dl.api.DTOs.Post;
using dl.api.Models;
using dl.api.Services.Interfaces;
using dl.api.Services.Interfaces.Repository;

namespace dl.api.Services.Implementation
{
    public class BlogService : IBlogService
    {
        private readonly IPostRepository _postRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IOpenAIService _openAIService;
        private readonly IMapper _mapper;

        public BlogService(IPostRepository postRepository, ICategoryRepository categoryRepository,
                           IMapper mapper, IOpenAIService openAIService)
        {
            _postRepository = postRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _openAIService = openAIService;
        }

        public async Task<IEnumerable<PostDto>> GetAllPostsAsync()
        {
            var posts = await _postRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<PostDto>>(posts);
        }

        public async Task<PostDto> GetPostBySlugAsync(string slug)
        {
            var post = await _postRepository.GetBySlugAsync(slug);
            return _mapper.Map<PostDto>(post);
        }

        public async Task<PostDto> CreatePostAsync(PostCreateDto dto)
        {
            var post = _mapper.Map<Post>(dto);

            post.Slug = GenerateSlug(dto.Title);

            post.Summary = await _openAIService.GenerateSummaryAsync(dto.Content);

            post.CreatedAt = DateTime.UtcNow;

            await _postRepository.AddAsync(post);
            await _postRepository.SaveChangesAsync();

            return _mapper.Map<PostDto>(post);
        }

        public async Task<PostDto> UpdatePostAsync(int id, PostUpdateDto dto)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null) return null;

            post.Title = dto.Title;
            post.Content = dto.Content;
            post.CategoryId = dto.CategoryId;

            post.Summary = await _openAIService.GenerateSummaryAsync(dto.Content);

            post.UpdatedAt = DateTime.UtcNow;
            post.Slug = GenerateSlug(dto.Title); 

            _postRepository.Update(post);
            await _postRepository.SaveChangesAsync();

            return _mapper.Map<PostDto>(post);
        }

        public async Task<bool> DeletePostAsync(int id)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null) return false;

            _postRepository.Delete(post);
            await _postRepository.SaveChangesAsync();
            return true;
        }


        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryCreateDto dto)
        {
            var category = _mapper.Map<Category>(dto);
            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();
            return _mapper.Map<CategoryDto>(category);
        }
        public async Task<CategoryDto> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            return _mapper.Map<CategoryDto>(category);
        }
        public async Task<CategoryDto> UpdateCategoryAsync(int id, CategoryUpdateDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return null;

            category.Name = dto.Name;
            category.Description = dto.Description;

            _categoryRepository.Update(category);
            await _categoryRepository.SaveChangesAsync();

            return _mapper.Map<CategoryDto>(category);
        }
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return false;

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveChangesAsync();
            return true;
        }

        private string GenerateSlug(string title)
        {
            
            string slug = title.ToLowerInvariant()
                .Replace(' ', '-')
                .Trim();
            
            return slug;
        }
    }
}
