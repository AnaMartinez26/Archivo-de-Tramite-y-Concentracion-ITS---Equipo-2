using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Data.Configurations;

public class ConfiguracionConfiguration : IEntityTypeConfiguration<Configuracion>
{
    public void Configure(EntityTypeBuilder<Configuracion> builder)
    {
        builder.ToTable("configuracion");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.Clave)
            .HasColumnName("clave")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(c => c.Valor)
            .HasColumnName("valor")
            .HasMaxLength(255)
            .IsRequired(false);

        builder.HasIndex(c => c.Clave)
            .IsUnique();
    }
}
