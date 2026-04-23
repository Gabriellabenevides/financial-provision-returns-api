namespace FinancialProvision.Returns.Application.Entities;

public class Devolucao
{
    public int Id { get; private set; }

    public int PedidoId { get; private set; }

    public string ProdutoNome { get; private set; } = null!;

    public decimal ValorProduto { get; private set; }

    public string Motivo { get; private set; } = null!;

    public DateTime DataSolicitacao { get; private set; }

    public StatusDevolucao Status { get; internal set; }

    private Devolucao() { }

    public Devolucao(int pedidoId, string produtoNome, decimal valor, string motivo)
    {
        PedidoId = pedidoId;
        ProdutoNome = produtoNome;
        ValorProduto = valor;
        Motivo = motivo;
        DataSolicitacao = DateTime.UtcNow;
        Status = StatusDevolucao.Solicitada;
    }

    public void Aprovar()
    {
        Status = StatusDevolucao.Aprovada;
    }
}