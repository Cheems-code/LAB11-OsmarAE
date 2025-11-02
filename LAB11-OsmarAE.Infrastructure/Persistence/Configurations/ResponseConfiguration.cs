using LAB11_OsmarAE.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LAB11_OsmarAE.Infrastructure.Configurations;

public class ResponseConfiguration : IEntityTypeConfiguration<Response>
{
    public void Configure(EntityTypeBuilder<Response> builder)
    {
        builder.ToTable("responses");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("response_id").ValueGeneratedNever();
        builder.Property(r => r.TicketId).HasColumnName("ticket_id").IsRequired();
        builder.Property(r => r.ResponderId).HasColumnName("responder_id").IsRequired();
        builder.Property(r => r.Message).HasColumnName("message").IsRequired().HasColumnType("text");
        builder.Property(r => r.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
    }
}