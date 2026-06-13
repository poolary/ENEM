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

        /// <summary>
        /// Transforma os JSONS dessas propriedades em strings
        /// </summary>
        /// <param name="modelBuilder"></param>
            protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Institution>().Property(x => x.InstitutionType).HasConversion<string>();
            modelBuilder.Entity<States>().Property(x => x.Region).HasConversion<string>();
            modelBuilder.Entity<Course>().Property(x => x.Modality).HasConversion<string>();
            modelBuilder.Entity<Course>().Property(x => x.Shift).HasConversion<string>();
            modelBuilder.Entity<Course>().Property(x => x.FormationType).HasConversion<string>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
