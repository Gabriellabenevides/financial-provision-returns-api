using FinancialProvision.Returns.Application.Entities;

namespace FinancialProvision.Returns.Application.Interfaces.Repositories;

public interface IDevolucaoRepository
{
    Task AddAsync(Devolucao devolucao);

    Task UpdateAsync(Devolucao devolucao);

    Task<Devolucao?> GetByIdAsync(int id);

    Task<IEnumerable<Devolucao>> GetAllAsync();
    Task SaveChangesAsync();
}