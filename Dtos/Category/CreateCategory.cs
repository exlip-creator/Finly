using System.ComponentModel.DataAnnotations;

namespace Finly.Dtos
{
    public sealed class CreateCategory
    {
        [Required(ErrorMessage = "is required")]
        public string? Name { get; set; }

        public string? Description { get; set; }
    }
}