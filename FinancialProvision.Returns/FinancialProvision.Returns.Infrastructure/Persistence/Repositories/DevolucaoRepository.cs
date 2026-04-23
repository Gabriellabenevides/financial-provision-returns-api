using FinancialProvision.Returns.Application.Entities;
using FinancialProvision.Returns.Application.Interfaces.Repositories;
using FinancialProvision.Returns.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FinancialProvision.Returns.Infrastructure.Persistence.Repositories;

public class DevolucaoRepository : IDevolucaoRepository
{
    private readonly ReturnsDbContext _context;

    public DevolucaoRepository(ReturnsDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Devolucao devolucao)
    {
        await _context.Devolucoes.AddAsync(devolucao);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Devolucao devolucao)
    {
        _context.Devolucoes.Update(devolucao);
        await _context.SaveChangesAsync();
    }

    public async Task<Devolucao?> GetByIdAsync(int id)
    {
        return await _context.Devolucoes.FindAsync(id);
    }

    public async Task<IEnumerable<Devolucao>> GetAllAsync()
    {
        return await _context.Devolucoes.ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
