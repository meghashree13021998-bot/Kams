using Kamsproject.Model;
using Microsoft.EntityFrameworkCore;
using panchayath.Model;
using System.Reflection.Emit;
using System.Xml;

namespace panchayath.DAL
{
    public class MyAppDBContext : DbContext
    {
        public MyAppDBContext(DbContextOptions options) : base(options)
        {
        }
      
        public DbSet<kamsapi> kamss { get; set; }
        public DbSet<apidis> kamskgid { get; set; }
       //public DbSet<Record> AYUSH_01 { get; set; }
        public DbSet<Record> Records { get; set; }
        public DbSet<nonkamsapi> nonkamsapis { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // base.OnModelCreating(builder);
            modelBuilder.Entity<UserLogin>(entity =>
            {
                entity.HasNoKey();
                entity.Property(e => e.UserName).HasMaxLength(20).IsUnicode(false);
                entity.Property(e => e.Password).HasMaxLength(20).IsUnicode(false);
            });
            {
                modelBuilder.Entity<kamsapi>()
                    .HasKey(k => k.kgid_No); // Assuming kgid_No is the primary key
            }
            modelBuilder.Entity<apidis>()
        .Property(a => a.Department_ID)
        .HasColumnName("department_id");
            base.OnModelCreating(modelBuilder);

            
        }

    }
}
