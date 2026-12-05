using Microsoft.EntityFrameworkCore;
using Finly.Models;

namespace Finly.Data
{
    public class ContextDB : DbContext
    {
        public ContextDB(DbContextOptions<ContextDB> options) : base(options) {}

        public DbSet<User> Users => Set<User>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Transaction> Transactions => Set<Transaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasColumnName("id");

                entity.HasIndex(e => e.NormalizedEmail)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasColumnName("email");

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasColumnName("password_hash");

                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("created_at");
            });

            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("accounts");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasColumnName("id");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasColumnName("user_id");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name");

                entity.Property(e => e.StartBalance)
                    .IsRequired()
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("start_balance");
                    
                entity.Property(e => e.Currency)
                    .IsRequired()
                    .HasColumnType("varchar(3)")
                    .HasColumnName("currency");

                entity.Property(e => e.IsArchived)
                    .IsRequired()
                    .HasColumnName("is_archived");

                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("created_at");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.ToTable(table => 
                {
                    table.HasCheckConstraint(
                        "CK_Accounts_Currency_Format", 
                        "currency IN ('RUB', 'USD', 'EUR', 'JPY', 'CAD', 'CNY')"
                    );
                });
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("categories");

                entity.HasKey(e => new { e.UserId, e.Id });

                entity.HasIndex(e => new { e.UserId, e.NormalizedName })
                    .IsUnique()
                    .HasDatabaseName("IX_Category_UserId_Name");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasColumnName("user_id");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name");

                entity.Property(e => e.Description)
                    .HasColumnName("description");

                entity.Property(e => e.IsArchived)
                    .IsRequired()
                    .HasColumnName("is_archived");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("transactions");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
                    .HasColumnName("id");

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasColumnName("user_id");

                entity.Property(e => e.AccountId)
                    .IsRequired()
                    .HasColumnName("account_id");

                entity.Property(e => e.CategoryId)
                    .IsRequired()
                    .HasColumnName("category_id");

                entity.Property(e => e.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("amount");

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasColumnType("varchar(10)")
                    .HasColumnName("type");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasColumnName("description");

                entity.Property(e => e.Date)
                    .IsRequired()
                    .HasColumnType("date")
                    .HasColumnName("date");

                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasColumnType("timestamp with time zone")
                    .HasColumnName("created_at");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Category)
                    .WithMany()
                    .HasForeignKey(e => new { e.UserId, e.CategoryId })
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Account)
                    .WithMany(a => a.Transactions)
                    .HasForeignKey(e => new { e.UserId, e.AccountId })
                    .HasPrincipalKey(a => new { a.UserId, a.Id })
                    .OnDelete(DeleteBehavior.Cascade);

                entity.ToTable(table => 
                {
                    table.HasCheckConstraint(
                        "CK_Transactions_Amount_Positive", 
                        "amount > 0"
                    );

                    table.HasCheckConstraint(
                        "CK_Transactions_Type_Enum", 
                        "type IN ('Income', 'Expense')"
                    );

                    table.HasCheckConstraint(
                        "CK_Transactions_Date_Valid", 
                        "date <= CURRENT_DATE"
                    );
                });
            });
        }
    }
}