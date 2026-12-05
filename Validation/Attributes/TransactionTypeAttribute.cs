using System.ComponentModel.DataAnnotations;
using Finly.Models;

namespace Finly.Validation.Attributes
{
    public sealed class TransactionTypeAttribute : ValidationAttribute
    {
        public TransactionTypeAttribute() : base("unsupported transaction type") {}

        public override bool IsValid(object? value)
        {
            if (value is null)
            {
                return true;
            }

            return value is string type 
                && Enum.IsDefined(typeof(TransactionType), type);
        }
    }
}