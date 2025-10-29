using System.ComponentModel.DataAnnotations;

namespace dl.api.DTOs.Category
{
    public class CategoryUpdateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
    }
}
