using Biblioteka.Application.Features.Knjige;
using Biblioteka.Application.Interfaces;
using Biblioteka.Infrastructure.AI;
using Biblioteka.Infrastructure.Identity;
using Biblioteka.Infrastructure.Persistence;
using Biblioteka.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BibliotekaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AplikacijskiKorisnik, IdentityRole>()
    .AddEntityFrameworkStores<BibliotekaDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(PretraziKnjigeQuery).Assembly));

builder.Services.AddValidatorsFromAssembly(typeof(KreirajKnjiguCommandValidator).Assembly);

builder.Services.AddHttpClient<IAsistentBibliotekeService, GeminiAsistentService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(60);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BibliotekaDbContext>();
    await DbInitializer.SeedAsync(context);
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();