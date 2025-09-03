using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskApp.Models;
namespace TaskApp.Data
{
    public class TaskApplicationContext : DbContext
    {
        public DbSet<TaskModel> Tasks { get; set; }
        public TaskApplicationContext( DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<TaskModel>( entity =>
            {
                entity.ToTable("TaskLog", "dbo");
                entity.Property(i => i.Id).ValueGeneratedOnAdd();
                entity.HasKey( i =>  i.Id );
                entity.Property(entity => entity.Title).IsRequired();
                entity.HasIndex(i => i.Id);
                entity.HasIndex( i => i.Title).IsUnique();
                entity.Property(i => i.EstimateHours).HasColumnName("EstimatedHours");
                entity.Property(i => i.Category).HasDefaultValue("N/A");

            });
        }

    }
}
