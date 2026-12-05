using System.ComponentModel.DataAnnotations;
using Finly.Models;

namespace Finly.Validation.Attributes
{
    public sealed class CurrencyAttribute : ValidationAttribute
    {
        public CurrencyAttribute() : base("unsupported currency") {}

        public override bool IsValid(object? value)
        {
            if (value is null)
            {
                return true;
            }

            return value is string currency 
                && Enum.IsDefined(typeof(AccountCurrency), currency);
        }
    }
}