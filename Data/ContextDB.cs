using Microsoft.EntityFrameworkCore;

namespace Finly.Data
{
    public class ContextDB : DbContext
    {
        public ContextDB(DbContextOptions<ContextDB> options) : base(options) {}
    }
}