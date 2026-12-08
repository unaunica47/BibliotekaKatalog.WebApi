namespace Biblioteka.Application.DTOs;

public record KreirajKnjiguDto(
    string Naslov,
    int GodinaIzdanja,
    int UkupnoPrimeraka,
    int ZanrId,
    int AutorId
);