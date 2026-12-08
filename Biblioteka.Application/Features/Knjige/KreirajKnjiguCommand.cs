using Biblioteka.Application.DTOs;
using Biblioteka.Application.Interfaces;
using Biblioteka.Domain.Entities;
using MediatR;

namespace Biblioteka.Application.Features.Knjige;

public record KreirajKnjiguCommand(
    string Naslov,
    int GodinaIzdanja,
    int UkupnoPrimeraka,
    int ZanrId,
    int AutorId
) : IRequest<KnjigaDto>;

public class KreirajKnjiguCommandHandler : IRequestHandler<KreirajKnjiguCommand, KnjigaDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public KreirajKnjiguCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<KnjigaDto> Handle(
        KreirajKnjiguCommand request,
        CancellationToken cancellationToken)
    {
        var zanr = await _unitOfWork.Zanrovi.GetByIdAsync(request.ZanrId, cancellationToken)
            ?? throw new KeyNotFoundException($"Žanr sa ID-jem {request.ZanrId} ne postoji.");

        var autor = await _unitOfWork.Autori.GetByIdAsync(request.AutorId, cancellationToken)
            ?? throw new KeyNotFoundException($"Autor sa ID-jem {request.AutorId} ne postoji.");

        var knjiga = new Knjiga
        {
            Naslov = request.Naslov.Trim(),
            GodinaIzdanja = request.GodinaIzdanja,
            UkupnoPrimeraka = request.UkupnoPrimeraka,
            SlobodnoPrimeraka = request.UkupnoPrimeraka,
            ZanrId = zanr.Id,
            AutorId = autor.Id
        };

        await _unitOfWork.Knjige.AddAsync(knjiga, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new KnjigaDto(
            knjiga.Id,
            knjiga.Naslov,
            knjiga.GodinaIzdanja,
            knjiga.UkupnoPrimeraka,
            knjiga.SlobodnoPrimeraka,
            zanr.Naziv,
            $"{autor.Ime} {autor.Prezime}"
        );
    }
}