namespace Finly.Models
{
    public sealed class User
    {
        public Guid Id { get; set; }
        private string _email = string.Empty;
        public string Email 
        { 
            get => _email;
            set 
            {
                _email = value.Trim();
                NormalizedEmail = _email.ToUpperInvariant();
            }
        }
        public string NormalizedEmail { get; private set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}