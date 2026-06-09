using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ENEM.EnemPoints;

namespace ENEM.Database
{
    public class EnemDbContext : DbContext
    {
        public EnemDbContext(DbContextOptions<EnemDbContext> options) : base(options) { }

        public DbSet <Institution> Institutions { get; set; }

        public DbSet<Campus> Campus { get; set; }

        public DbSet<Course> Courses { get; set; }           
        public DbSet<States> States { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Institution>().Property(x => x.InstitutionType).HasConversion<string>();
            modelBuilder.Entity<States>().Property(x => x.Region).HasConversion<string>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
