namespace FinancialProvision.Returns.Application.DTOs;

public class CreateDevolucaoDto
{
    public int PedidoId { get; set; }

    public string ProdutoNome { get; set; } = string.Empty;

    public decimal ValorProduto { get; set; }

    public string Motivo { get; set; } = string.Empty;
}