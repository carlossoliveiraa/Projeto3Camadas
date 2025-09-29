using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto3Camadas.Application.Entities;

namespace Projeto3Camadas.Infra.Configurations
{
    public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.ToTable("Pedidos");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Numero)
                   .HasMaxLength(30)
                   .IsRequired();

            builder.Property(p => p.Cliente)
                   .HasMaxLength(120)
                   .IsRequired();

            builder.Property(p => p.Data)
                   .IsRequired();

            builder.Property(p => p.Total)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.HasMany(p => p.Itens)
                   .WithOne(i => i.Pedido!)
                   .HasForeignKey(i => i.PedidoId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
