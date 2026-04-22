using FinancialProvision.Returns.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinancialProvision.Returns.Infrastructure.Persistence.Configurations;

public class DevolucaoConfiguration : IEntityTypeConfiguration<Devolucao>
{
    public void Configure(EntityTypeBuilder<Devolucao> builder)
    {
        builder.ToTable("Devolucoes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PedidoId)
            .IsRequired();

        builder.Property(x => x.ProdutoNome)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ValorProduto)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(x => x.Motivo)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.DataSolicitacao)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();
    }
}