using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Finly.Validation.Attributes
{
    public sealed class EmailFormatAttribute : ValidationAttribute
    {
        private const string _emailPattern = 
            @"\A(?=.{1,254}\z)(?=[^@]{1,64}@)" +
            @"[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+" +
            @"(?:\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*" +
            @"@(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+" +
            @"[A-Za-z]{2,63}\z";

        public EmailFormatAttribute() : base("invalid email format") {}

        public override bool IsValid(object? value)
        {
            if (value is null)
            {
                return true;
            }

            return value is string email && 
                Regex.IsMatch(
                    email,
                    _emailPattern,
                    RegexOptions.None,
                    TimeSpan.FromMilliseconds(100)
                );
        }
    }
}