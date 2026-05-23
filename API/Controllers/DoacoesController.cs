using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ecclesia.API.DTOs;
using Ecclesia.Application.Doacoes.Commands.CreateDoacao;
using Ecclesia.Application.Doacoes.Queries.GetDoacoesById;
using Ecclesia.Application.Doacoes.Shared;
using Ecclesia.Application.Doacoes.Queries.GetByPeriodo;
using Ecclesia.Application.Doacoes.Queries.GetByTipo;
using Ecclesia.Application.Doacoes.Queries.GetTotalArrecadado;
namespace Ecclesia.API.Controllers;

[ApiController]
[Route("api/doacoes")]
public sealed class DoacoesController : ControllerBase
{
    private readonly ILogger<DoacoesController> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public DoacoesController(
        ILogger<DoacoesController> logger,
        IMediator mediator,
        IMapper mapper)
    {
        _logger = logger;
        _mediator = mediator;
        _mapper = mapper;
    }

    // =========================
    // CREATE
    // =========================

    [HttpPost]
    public async Task<ActionResult<DoacoesResponse>> Create(
        [FromBody] DoacoesDTO dto)
    {
        _logger.LogInformation("Creating donation for {Nome}", dto?.Nome);

        var command = _mapper.Map<CreateDoacaoCommand>(dto);

        var result = await _mediator.Send(command);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    // =========================
    // GET BY ID
    // =========================

    [HttpGet("{id}")]
    public async Task<ActionResult<DoacoesResponse>> GetById(Guid id)
    {
        _logger.LogInformation("Getting donation with ID {Id}", id);

        var query = new GetDoacoesByIdQuery(id);

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // =========================
    // GET BY PERIODO
    // =========================

    [HttpGet("periodo")]
    public async Task<ActionResult<List<DoacoesResponse>>> GetByPeriodo(
        [FromQuery] DateTime inicio,
        [FromQuery] DateTime fim)
    {
        _logger.LogInformation("Getting donations between {Inicio} and {Fim}", inicio, fim);

        var query = new GetDoacoesByPeriodoQuery(inicio, fim);

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // =========================
    // GET BY TIPO
    // =========================

    [HttpGet("tipo/{tipo}")]
    public async Task<ActionResult<List<DoacoesResponse>>> GetByTipo(string tipo)
    {
        _logger.LogInformation("Getting donations by type {Tipo}", tipo);

        var query = new GetDoacoesByTipoQuery(tipo);

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // =========================
    // TOTAL ARRECADADO
    // =========================

    [HttpGet("total")]
    public async Task<ActionResult<decimal>> GetTotalArrecadado()
    {
        _logger.LogInformation("Getting total arrecadado");

        var query = new GetTotalArrecadadoQuery();

        var result = await _mediator.Send(query);

        return Ok(result);
    }


}