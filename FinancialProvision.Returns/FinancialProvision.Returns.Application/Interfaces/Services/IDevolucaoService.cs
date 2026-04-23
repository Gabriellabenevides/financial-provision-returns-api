using FinancialProvision.Returns.Application.DTOs;

namespace FinancialProvision.Returns.Application.Interfaces.Services;

public interface IDevolucaoService
{
    Task CriarAsync(CreateDevolucaoDto dto);

    Task AprovarAsync(int id);

    Task<IEnumerable<ReadDevolucaoDto>> ObterTodosAsync();
    Task RecusarAsync(int id);
}