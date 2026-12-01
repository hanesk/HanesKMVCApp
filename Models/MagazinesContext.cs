using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HanesKMVCApp.Models
{
    public class MagazinesContext : DbContext
    {
        public MagazinesContext(DbContextOptions<MagazinesContext> options) : base(options)
        { }
        public DbSet<Magazines> MagazineIssues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Magazines>().HasData(
                new Magazines
                {
                    ID = 19,
                    Title = "Pretty Princesses"
                },
                new Magazines
                {
                    ID = 22,
                    Title = "Going Bananas"

                },
                new Magazines
                {
                    ID = 26,
                    Title = "Lace and Luxury"
                },
                new Magazines
                {
                    ID = 31,
                    Title = "Fright Night"
                },
                new Magazines
                {
                    ID = 45,
                    Title = "Turkey Time"
                }
            );

        }
    }
}
