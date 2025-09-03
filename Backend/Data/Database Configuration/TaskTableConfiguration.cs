using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApp.Models;

namespace TaskApp.Data.Database_Configuration
{
    public class TaskTableConfiguration : IEntityTypeConfiguration<TaskModel>
    {
        public void Configure(EntityTypeBuilder<TaskModel> builder)
        {
            builder.ToTable("TaskLog", "dbo");
            builder.Property(i => i.Id).ValueGeneratedOnAdd();
            builder.HasKey(i => i.Id);
            builder.Property(entity => entity.Title).IsRequired();
            builder.HasIndex(i => i.Id);
            builder.HasIndex(i => i.Title).IsUnique();
            builder.Property(i => i.EstimateHours).HasColumnName("EstimatedHours");
            builder.Property(i => i.Category).HasDefaultValue("N/A");
            
        }
    }
}
