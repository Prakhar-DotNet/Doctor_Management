using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Doctor_Management.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
       
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configure User entity
            //modelBuilder.Entity<User>()
            //    //.Property(u => u.Name)
            //   // .IsRequired()
            //    .HasMaxLength(100);

           

            base.OnModelCreating(modelBuilder);
        }
    }
}
