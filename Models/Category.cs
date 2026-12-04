namespace Finly.Models
{
    public sealed class Category
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        private string _name = string.Empty;
        public string Name 
        {
            get => _name;
            set 
            {
                _name = value.Trim();
                NormalizedName = _name.ToUpperInvariant();
            }
        }
        public string NormalizedName { get; private set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsArchived { get; set; } = false;

        public User User { get; set; } = null!;
    }
}