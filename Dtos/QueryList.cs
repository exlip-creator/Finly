using System.ComponentModel.DataAnnotations;

namespace Finly.Dtos
{
    public abstract class QueryList
    {
        [Range(1, int.MaxValue, ErrorMessage = "must be greater or equal 1")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "must be between 1 and 100")]
        public int PageSize { get; set; } = 20;
    }
}