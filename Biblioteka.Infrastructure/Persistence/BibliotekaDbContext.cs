using Biblioteka.Domain.Entities;
using Biblioteka.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Infrastructure.Persistence;

public class BibliotekaDbContext : IdentityDbContext<AplikacijskiKorisnik>
{
	public BibliotekaDbContext(DbContextOptions<BibliotekaDbContext> options)
		: base(options)
	{
	}

	public DbSet<Zanr> Zanrovi => Set<Zanr>();
	public DbSet<Autor> Autori => Set<Autor>();
	public DbSet<Knjiga> Knjige => Set<Knjiga>();
	public DbSet<Pozajmica> Pozajmice => Set<Pozajmica>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Zanr>(entity =>
		{
			entity.HasKey(z => z.Id);
			entity.Property(z => z.Naziv).IsRequired().HasMaxLength(100);
			entity.HasIndex(z => z.Naziv).IsUnique();
		});

		modelBuilder.Entity<Autor>(entity =>
		{
			entity.HasKey(a => a.Id);
			entity.Property(a => a.Ime).IsRequired().HasMaxLength(100);
			entity.Property(a => a.Prezime).IsRequired().HasMaxLength(100);
		});

		modelBuilder.Entity<Knjiga>(entity =>
		{
			entity.HasKey(k => k.Id);
			entity.Property(k => k.Naslov).IsRequired().HasMaxLength(200);

			entity.HasOne(k => k.Zanr)
				.WithMany(z => z.Knjige)
				.HasForeignKey(k => k.ZanrId)
				.OnDelete(DeleteBehavior.Restrict);

			entity.HasOne(k => k.Autor)
				.WithMany(a => a.Knjige)
				.HasForeignKey(k => k.AutorId)
				.OnDelete(DeleteBehavior.Restrict);
		});

		modelBuilder.Entity<Pozajmica>(entity =>
		{
			entity.HasKey(p => p.Id);

			entity.HasOne(p => p.Knjiga)
				.WithMany(k => k.Pozajmice)
				.HasForeignKey(p => p.KnjigaId)
				.OnDelete(DeleteBehavior.Restrict);

			entity.HasOne<AplikacijskiKorisnik>()
				.WithMany(u => u.Pozajmice)
				.HasForeignKey(p => p.KorisnikId)
				.OnDelete(DeleteBehavior.Restrict);
		});
	}
}