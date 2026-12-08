namespace Biblioteka.Application.DTOs;

public record KnjigaDto(
    int Id,
    string Naslov,
    int GodinaIzdanja,
    int UkupnoPrimeraka,
    int SlobodnoPrimeraka,
    string ZanrNaziv,
    string AutorPunoIme
);