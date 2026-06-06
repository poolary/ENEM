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

        public DbSet <Universities> Universities { get; set; }

        public DbSet<Campus> Campus { get; set; }

        public DbSet<Course> Courses { get; set; }           
    }
}
