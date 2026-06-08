using DAL.DomainModel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace DAL.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }

   

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // all confiq class 

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


        public DbSet<Student> Students { get; set; }
        public DbSet<Groupp> Groups { get; set; }
    }
}
