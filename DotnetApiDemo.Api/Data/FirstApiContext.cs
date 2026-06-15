using DotnetApiDemo.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DotnetApiDemo.Api.Data
{
    public class FirstApiContext : DbContext
    {
        public FirstApiContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    ID = 1,
                    Title = "Introduction to Algorithms",
                    Author = "Thomas H. Cormen",
                    YearPublished = 2009
                },
                new Book
                {
                    ID = 2,
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    YearPublished = 2008
                },
                new Book
                {
                    ID = 3,
                    Title = "Design Patterns",
                    Author = "Erich Gamma",
                    YearPublished = 1994
                },
                new Book
                {
                    ID = 4,
                    Title = "Artificial Intelligence: A Modern Approach",
                    Author = "Stuart Russell",
                    YearPublished = 2010
                },
                new Book
                {
                    ID = 5,
                    Title = "Database System Concepts",
                    Author = "Abraham Silberschatz",
                    YearPublished = 2011
                }
            );
        }

        public DbSet<Book> Books { get; set; }
    }
}
