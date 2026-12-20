using System.ComponentModel.DataAnnotations;

namespace Finly.Dtos
{
    public sealed class CreateCategory
    {
        [Required(ErrorMessage = "{0}: is required")]
        public string? Name { get; set; }

        public string? Description { get; set; }
    }
}