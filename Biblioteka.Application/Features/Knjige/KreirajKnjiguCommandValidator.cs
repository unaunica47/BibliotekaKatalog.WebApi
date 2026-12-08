using FluentValidation;

namespace Biblioteka.Application.Features.Knjige;

public class KreirajKnjiguCommandValidator : AbstractValidator<KreirajKnjiguCommand>
{
    public KreirajKnjiguCommandValidator()
    {
        RuleFor(x => x.Naslov)
            .NotEmpty().WithMessage("Naslov knjige je obavezan.")
            .MaximumLength(200).WithMessage("Naslov knjige može imati najviše 200 karaktera.");

        RuleFor(x => x.GodinaIzdanja)
            .InclusiveBetween(1400, DateTime.UtcNow.Year)
            .WithMessage($"Godina izdanja mora biti između 1400. i {DateTime.UtcNow.Year}.");

        RuleFor(x => x.UkupnoPrimeraka)
            .GreaterThan(0).WithMessage("Ukupan broj primeraka mora biti veći od 0.");

        RuleFor(x => x.ZanrId)
            .GreaterThan(0).WithMessage("Žanr je obavezan.");

        RuleFor(x => x.AutorId)
            .GreaterThan(0).WithMessage("Autor je obavezan.");
    }
}