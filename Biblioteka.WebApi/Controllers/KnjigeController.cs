using Biblioteka.Application.DTOs;
using Biblioteka.Application.Features.Knjige;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteka.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KnjigeController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IValidator<KreirajKnjiguCommand> _kreirajValidator;

    public KnjigeController(
        IMediator mediator,
        IValidator<KreirajKnjiguCommand> kreirajValidator)
    {
        _mediator = mediator;
        _kreirajValidator = kreirajValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<KnjigaDto>>> Pretrazi(
        [FromQuery] string? naslov,
        [FromQuery] int? zanrId,
        [FromQuery] int? autorId,
        [FromQuery] bool samoSlobodne = false,
        CancellationToken cancellationToken = default)
    {
        var rezultat = await _mediator.Send(
            new PretraziKnjigeQuery(naslov, zanrId, autorId, samoSlobodne),
            cancellationToken);

        return Ok(rezultat);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<KnjigaDto>> Kreiraj(
        [FromBody] KreirajKnjiguDto dto,
        CancellationToken cancellationToken)
    {
        var command = new KreirajKnjiguCommand(
            dto.Naslov,
            dto.GodinaIzdanja,
            dto.UkupnoPrimeraka,
            dto.ZanrId,
            dto.AutorId);

        var validacija = await _kreirajValidator.ValidateAsync(command, cancellationToken);
        if (!validacija.IsValid)
        {
            return BadRequest(validacija.Errors.Select(e => e.ErrorMessage));
        }

        try
        {
            var kreirana = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(Pretrazi), new { id = kreirana.Id }, kreirana);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}