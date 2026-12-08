using Biblioteka.Application.DTOs;
using Biblioteka.Application.Interfaces;
using MediatR;

namespace Biblioteka.Application.Features.Knjige;

public record PretraziKnjigeQuery(
    string? Naslov = null,
    int? ZanrId = null,
    int? AutorId = null,
    bool SamoSlobodne = false
) : IRequest<IReadOnlyList<KnjigaDto>>;

public class PretraziKnjigeQueryHandler : IRequestHandler<PretraziKnjigeQuery, IReadOnlyList<KnjigaDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public PretraziKnjigeQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<KnjigaDto>> Handle(
        PretraziKnjigeQuery request,
        CancellationToken cancellationToken)
    {
        var knjige = await _unitOfWork.Knjige.PretraziKnjigeAsync(
            request.Naslov,
            request.ZanrId,
            request.AutorId,
            request.SamoSlobodne,
            cancellationToken);

        return knjige.Select(k => new KnjigaDto(
            k.Id,
            k.Naslov,
            k.GodinaIzdanja,
            k.UkupnoPrimeraka,
            k.SlobodnoPrimeraka,
            k.Zanr?.Naziv ?? string.Empty,
            k.Autor is not null ? $"{k.Autor.Ime} {k.Autor.Prezime}" : string.Empty
        )).ToList();
    }
}