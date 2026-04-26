using FinancialProvision.Returns.Application.DTOs;
using FinancialProvision.Returns.Application.Entities;
using FinancialProvision.Returns.Application.Events;
using FinancialProvision.Returns.Application.Interfaces.Messaging;
using FinancialProvision.Returns.Application.Interfaces.Repositories;
using FinancialProvision.Returns.Application.Interfaces.Services;

namespace FinancialProvision.Returns.Application.Services;

public class DevolucaoService : IDevolucaoService
{
    private readonly IDevolucaoRepository _repository;
    private readonly IRabbitMqPublisher _publisher;

    public DevolucaoService(IDevolucaoRepository repository, IRabbitMqPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task CriarAsync(CreateDevolucaoDto dto)
    {
        var devolucao = new Devolucao(
            dto.PedidoId,
            dto.ProdutoNome,
            dto.ValorProduto,
            dto.Motivo
        );

        await _repository.AddAsync(devolucao);
    }

    public async Task AprovarAsync(int id)
    {
        var devolucao = await _repository.GetByIdAsync(id);

        if (devolucao == null)
            throw new Exception("Devolução não encontrada");

        devolucao.Aprovar();

        await _repository.UpdateAsync(devolucao);

        await _publisher.Publicar(new DevolucaoAprovadaEvent
        {
            DevolucaoId = devolucao.Id,
            Valor = devolucao.ValorProduto,
            Ano = DateTime.Now.Year,
            Mes = DateTime.Now.Month
        });
    }

    public async Task<IEnumerable<ReadDevolucaoDto>> ObterTodosAsync()
    {
        var lista = await _repository.GetAllAsync();

        return lista.Select(x => new ReadDevolucaoDto
        {
            Id = x.Id,
            PedidoId = x.PedidoId,
            ProdutoNome = x.ProdutoNome,
            ValorProduto = x.ValorProduto,
            Motivo = x.Motivo,
            DataSolicitacao = x.DataSolicitacao,
            Status = (int)x.Status
        });
    }
    public async Task RecusarAsync(int id)
    {
        var devolucao = await _repository.GetByIdAsync(id);

        if (devolucao == null)
            throw new Exception("Devolução não encontrada");

        if (devolucao.Status != StatusDevolucao.Solicitada)
            throw new Exception("A devolução já foi processada");

        devolucao.Status = StatusDevolucao.Recusada;

        await _repository.SaveChangesAsync();
    }
}