using LAB11_OsmarAE.Domain.Entities;
using LAB11_OsmarAE.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB11_OsmarAE.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("tickets");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id).HasColumnName("ticket_id").ValueGeneratedNever();
        builder.Property(t => t.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(t => t.Title).HasColumnName("title").IsRequired().HasMaxLength(255);
        builder.Property(t => t.Description).HasColumnName("description").HasColumnType("text");
        
        builder.Property(t => t.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion(
                // Función para convertir del Enum a la DB (lo pasa a minúsculas)
                statusEnum => statusEnum.ToString().ToLower(), 
                // Función para convertir de la DB al Enum (ignora mayúsculas/minúsculas al leer)
                statusString => (TicketStatus)Enum.Parse(typeof(TicketStatus), statusString, true)
            ); 

        builder.Property(t => t.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        builder.Property(t => t.ClosedAt).HasColumnName("closed_at");

        // Relación con Respuestas
        builder.HasMany(t => t.Responses)
            .WithOne()
            .HasForeignKey("ticket_id"); // EF Core sabe que la FK está en la tabla 'responses'
            
        // Le dice a EF Core que use el campo privado _responses para la colección.
        builder.Navigation(t => t.Responses).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}