using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projeto3Camadas.Application.Entities;

namespace Projeto3Camadas.Infra.Configurations
{
    public class ItemPedidoConfiguration : IEntityTypeConfiguration<ItemPedido>
    {
        public void Configure(EntityTypeBuilder<ItemPedido> builder)
        {
            builder.ToTable("ItensPedido");
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Produto)
                   .HasMaxLength(120)
                   .IsRequired();

            builder.Property(i => i.Quantidade)
                   .IsRequired();

            builder.Property(i => i.PrecoUnitario)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(i => i.Subtotal)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();
        }
    }
}
