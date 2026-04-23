using FinancialProvision.Returns.Application.DTOs;
using FinancialProvision.Returns.Application.Entities;
using FinancialProvision.Returns.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinancialProvision.Returns.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevolucaoController : ControllerBase
{
    private readonly IDevolucaoService _service;

    public DevolucaoController(IDevolucaoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateDevolucaoDto dto)
    {
        await _service.CriarAsync(dto);
        return Ok();
    }

    [HttpPut("{id}/aprovar")]
    public async Task<IActionResult> Aprovar(int id)
    {
        await _service.AprovarAsync(id);
        return NoContent();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.ObterTodosAsync();
        return Ok(result);
    }

    [HttpPut("{id}/recusar")]
    public async Task<IActionResult> Recusar(int id)
    {
        await _service.RecusarAsync(id);
        return NoContent();
    }
}