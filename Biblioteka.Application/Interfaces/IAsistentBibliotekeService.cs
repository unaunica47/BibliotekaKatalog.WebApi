namespace Biblioteka.Application.Interfaces;

public interface IAsistentBibliotekeService
{
    Task<string> OdgovoriNaUpitAsync(string pitanje, CancellationToken cancellationToken = default);
}