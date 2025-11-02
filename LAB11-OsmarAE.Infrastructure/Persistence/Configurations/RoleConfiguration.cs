using LAB11_OsmarAE.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB11_OsmarAE.Infrastructure.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles");
        builder.HasKey(r => r.Id);
        
        builder.Property(r => r.Id)
            .HasColumnName("role_id")
            .ValueGeneratedNever(); 
        
        builder.Property(r => r.RoleName)
            .HasColumnName("role_name")
            .IsRequired()
            .HasMaxLength(50);
            
        builder.HasIndex(r => r.RoleName).IsUnique();
    }
}