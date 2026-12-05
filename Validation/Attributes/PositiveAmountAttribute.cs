using System.ComponentModel.DataAnnotations;
using Finly.Models;

namespace Finly.Validation.Attributes
{
    public sealed class PositiveAmountAttribute : ValidationAttribute
    {
        public PositiveAmountAttribute() : base("must be greater or equal 0") {}

        public override bool IsValid(object? value)
        {
            if (value is null)
            {
                return true;
            }

            return value is decimal amount && amount >= 0m;
        }
    }
}