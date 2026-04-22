namespace FinancialProvision.Returns.Application.DTOs;

public class ReadDevolucaoDto
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public string ProdutoNome { get; set; } = string.Empty;

    public decimal ValorProduto { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public DateTime DataSolicitacao { get; set; }

    public int Status { get; set; }
}