using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MonfernoRingItems.Entities;



//Add-Migration InitialMonfernoMigration
//dotnet ef migrations add InitialMonfernoMigration
//Update-Database
//dotnet ef database update


namespace MonfernoRingItems.DataContext
{
    public class AppDbContext : IdentityDbContext<User,IdentityRole<Guid>,Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        //public DbSet<User> Users { get; set; }
        public DbSet<Balance> Balances { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionEntry> TransactionEntries { get; set; }


        //public DbSet<User> Users { get; set; }
        //public DbSet<Company> Companies { get; set; }
        //public DbSet<CompanyEmployee> CompanyEmployees { get; set; }

        //public DbSet<Food> Foods { get; set; }
        //public DbSet<FoodIngredients> FoodIngredients { get; set; }
        //public DbSet<FoodIngredientUsage> FoodIngredientsUsage { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.UseOpenIddict<Guid>();

            modelBuilder.Entity<User>()
                .HasMany(u => u.Balances)
                .WithOne(b => b.User)
                .HasForeignKey(bk => bk.UserId);

            modelBuilder.Entity<Balance>()
                .Property(x => x.Version)
                .IsConcurrencyToken();

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.SenderAccount)
                .WithMany()
                .HasForeignKey(t => t.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.RecieverAccount)
                .WithMany()
                .HasForeignKey(t => t.RecieverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TransactionEntry>()
                .HasOne(t => t.Transaction)
                .WithMany()
                .HasForeignKey(t => t.TransactionId);

            //modelBuilder.Entity<TransactionEntry>()
            //    .HasOne(t => t.Transaction)
            //    .WithMany()
            //    .HasForeignKey(t => t.TransactionId);


            // Composite key for CompanyEmployee
            //modelBuilder.Entity<CompanyEmployee>()
            //    .HasKey(ce => new { ce.CompanyId, ce.EmployeeId });

            // CompanyEmployee -> Company (many-to-one)
            //modelBuilder.Entity<CompanyEmployee>()
            //    .HasOne(ce => ce.Company)
            //    .WithMany(c => c.CompanyEmployees)
            //    .HasForeignKey(ce => ce.CompanyId);

            // CompanyEmployee -> User (many-to-one)
            //modelBuilder.Entity<CompanyEmployee>()
            //    .HasOne(ce => ce.Employee)
            //    .WithMany(u => u.CompanyEmployees)
            //    .HasForeignKey(ce => ce.EmployeeId);

            //modelBuilder.Entity<FoodIngredientUsage>()
            //    .HasKey(fiu => new { fiu.foodId, fiu.foodIngredientId });

            //modelBuilder.Entity<FoodIngredientUsage>()
            //    .HasOne(fiu => fiu.food)
            //    .WithMany(f => f.IngredientsUsage)
            //    .HasForeignKey(fiu => fiu.foodId);

            //modelBuilder.Entity<FoodIngredientUsage>()
            //    .HasOne(fiu => fiu.foodIngredients)
            //    .WithMany(i => i.FoodsUsage)
            //    .HasForeignKey(fiu => fiu.foodIngredientId);
        }
    }
}
