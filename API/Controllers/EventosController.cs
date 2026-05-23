using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ecclesia.API.DTOs;
using Ecclesia.Application.Eventos.Commands.CreateEvento;
using Ecclesia.Application.Eventos.Queries.GetEventoById;
using Ecclesia.Application.Eventos.Shared;
using Ecclesia.Application.Eventos.Commands.DeleteEvento;
using Ecclesia.Application.Eventos.Queries.GetEventoPorTitulo;
using Ecclesia.Application.Eventos.Queries.GetEventos;
using Ecclesia.Application.Eventos.Queries.GetEventosPorPeriodo;
namespace Ecclesia.API.Controllers;

[ApiController]
[Route("api/eventos")]
public sealed class EventosController : ControllerBase
{
    private readonly ILogger<EventosController> _logger;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public EventosController(
        ILogger<EventosController> logger,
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
    public async Task<ActionResult<EventoResponse>> Create(
        [FromBody] EventoDTO dto)
    {
        _logger.LogInformation("Creating event for {Titulo}", dto?.Titulo);

        var command = _mapper.Map<CreateEventoCommand>(dto);

        var result = await _mediator.Send(command);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }
    
    // =========================
    // GET ALL
    // =========================

    [HttpGet]
    public async Task<ActionResult<List<EventoResponse>>> GetAll()
    {
        _logger.LogInformation("Getting all events");

        var query = new GetEventosQuery();

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // =========================
    // GET BY ID
    // =========================

    [HttpGet("{id}")]
    public async Task<ActionResult<EventoResponse>> GetById(Guid id)
    {
        _logger.LogInformation("Getting event by id {Id}", id);

        var query = new GetEventoByIdQuery(id);

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // =========================
    // GET BY TITULO
    // =========================

    [HttpGet("titulo/{titulo}")]
    public async Task<ActionResult<EventoResponse>> GetByTitulo(string titulo)
    {
        _logger.LogInformation("Getting event by title {Titulo}", titulo);

        var query = new GetEventoPorTituloQuery(titulo);

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // =========================
    // GET BY PERIOD
    // =========================

    [HttpGet("periodo")]
    public async Task<ActionResult<List<EventoResponse>>> GetByPeriodo(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim)
    {
        _logger.LogInformation(
            "Getting events between {Inicio} and {Fim}",
            dataInicio, dataFim);

        var query = new GetEventosPorPeriodoQuery(dataInicio, dataFim);

        var result = await _mediator.Send(query);

        return Ok(result);
    }

    // =========================
    // DELETE
    // =========================

    [HttpDelete("{id}")]
    public async Task<ActionResult<EventoResponse>> Delete(Guid id)
    {
        _logger.LogInformation("Deleting event {Id}", id);

        var command = new DeleteEventoCommand(id);

        var result = await _mediator.Send(command);

        return Ok(result);
    }
}