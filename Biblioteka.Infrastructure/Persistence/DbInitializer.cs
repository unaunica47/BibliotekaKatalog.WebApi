using Biblioteka.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(BibliotekaDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Zanrovi.AnyAsync())
            return;

        // 1. Žanrovi
        var klasik = new Zanr { Naziv = "Klasik" };
        var fantastika = new Zanr { Naziv = "Fantastika" };
        var triler = new Zanr { Naziv = "Triler" };
        var horor = new Zanr { Naziv = "Horor" };
        var romansa = new Zanr { Naziv = "Romansa" };
        var distopija = new Zanr { Naziv = "Distopija" };
        var drama = new Zanr { Naziv = "Drama" };
        var filozofska = new Zanr { Naziv = "Filozofska fikcija" };

        await context.Zanrovi.AddRangeAsync(klasik, fantastika, triler, horor, romansa, distopija, drama, filozofska);

        // 2. Autori
        var emilyBronte = new Autor { Ime = "Emily", Prezime = "Brontë" };
        var charlotteBronte = new Autor { Ime = "Charlotte", Prezime = "Brontë" };
        var anneBronte = new Autor { Ime = "Anne", Prezime = "Brontë" };
        var alexMichaelides = new Autor { Ime = "Alex", Prezime = "Michaelides" };
        var lmMontgomery = new Autor { Ime = "L. M.", Prezime = "Montgomery" };
        var donatoCarrisi = new Autor { Ime = "Donato", Prezime = "Carrisi" };
        var stephenKing = new Autor { Ime = "Stephen", Prezime = "King" };
        var sylviaPlath = new Autor { Ime = "Sylvia", Prezime = "Plath" };
        var janeAusten = new Autor { Ime = "Jane", Prezime = "Austen" };
        var jkRowling = new Autor { Ime = "J. K.", Prezime = "Rowling" };
        var khaledHosseini = new Autor { Ime = "Khaled", Prezime = "Hosseini" };
        var pauloCoelho = new Autor { Ime = "Paulo", Prezime = "Coelho" };
        var lauraNowlin = new Autor { Ime = "Laura", Prezime = "Nowlin" };
        var colleenHoover = new Autor { Ime = "Colleen", Prezime = "Hoover" };
        var suzanneCollins = new Autor { Ime = "Suzanne", Prezime = "Collins" };
        var virginiaWoolf = new Autor { Ime = "Virginia", Prezime = "Woolf" };
        var leoTolstoy = new Autor { Ime = "Leo", Prezime = "Tolstoy" };
        var fyodorDostoevsky = new Autor { Ime = "Fyodor", Prezime = "Dostoevsky" };
        var georgeOrwell = new Autor { Ime = "George", Prezime = "Orwell" };
        var franzKafka = new Autor { Ime = "Franz", Prezime = "Kafka" };
        var williamShakespeare = new Autor { Ime = "William", Prezime = "Shakespeare" };
        var maryShelley = new Autor { Ime = "Mary", Prezime = "Shelley" };
        var rebeccaRoss = new Autor { Ime = "Rebecca", Prezime = "Ross" };
        var lynnPainter = new Autor { Ime = "Lynn", Prezime = "Painter" };
        var juliaQuinn = new Autor { Ime = "Julia", Prezime = "Quinn" };
        var aliHazelwood = new Autor { Ime = "Ali", Prezime = "Hazelwood" };
        var emilyHenry = new Autor { Ime = "Emily", Prezime = "Henry" };
        var louisaMayAlcott = new Autor { Ime = "Louisa May", Prezime = "Alcott" };

        await context.Autori.AddRangeAsync(
            emilyBronte, charlotteBronte, anneBronte, alexMichaelides, lmMontgomery,
            donatoCarrisi, stephenKing, sylviaPlath, janeAusten, jkRowling,
            khaledHosseini, pauloCoelho, lauraNowlin, colleenHoover, suzanneCollins,
            virginiaWoolf, leoTolstoy, fyodorDostoevsky, georgeOrwell, franzKafka,
            williamShakespeare, maryShelley, rebeccaRoss, lynnPainter, juliaQuinn,
            aliHazelwood, emilyHenry, louisaMayAlcott
        );

        // 3. Knjige (ostavljamo nekoliko sa 0 slobodnih primeraka da AI asistent ima realne scenarije)
        var knjige = new List<Knjiga>
        {
            new() { Naslov = "Wuthering Heights", GodinaIzdanja = 1847, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = emilyBronte },
            new() { Naslov = "Jane Eyre", GodinaIzdanja = 1847, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 3, Zanr = klasik, Autor = charlotteBronte },
            new() { Naslov = "The Professor", GodinaIzdanja = 1857, UkupnoPrimeraka = 2, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = charlotteBronte },
            new() { Naslov = "Villette", GodinaIzdanja = 1853, UkupnoPrimeraka = 2, SlobodnoPrimeraka = 1, Zanr = klasik, Autor = charlotteBronte },
            new() { Naslov = "Agnes Grey", GodinaIzdanja = 1847, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 3, Zanr = klasik, Autor = anneBronte },
            new() { Naslov = "The Tenant of the Wildfell Hall", GodinaIzdanja = 1848, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = anneBronte },

            new() { Naslov = "The Silent Patient", GodinaIzdanja = 2019, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 0, Zanr = triler, Autor = alexMichaelides },
            new() { Naslov = "Anne of Green Gables", GodinaIzdanja = 1908, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 4, Zanr = klasik, Autor = lmMontgomery },
            new() { Naslov = "Anne of Avonlea", GodinaIzdanja = 1909, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = lmMontgomery },

            new() { Naslov = "The Whisperer", GodinaIzdanja = 2009, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 1, Zanr = triler, Autor = donatoCarrisi },
            new() { Naslov = "Into the Labyrinth", GodinaIzdanja = 2017, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 3, Zanr = triler, Autor = donatoCarrisi },

            new() { Naslov = "Carrie", GodinaIzdanja = 1974, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = horor, Autor = stephenKing },
            new() { Naslov = "Pet Sematary", GodinaIzdanja = 1983, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 1, Zanr = horor, Autor = stephenKing },
            new() { Naslov = "The Bell Jar", GodinaIzdanja = 1963, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = sylviaPlath },

            new() { Naslov = "Pride and Prejudice", GodinaIzdanja = 1813, UkupnoPrimeraka = 6, SlobodnoPrimeraka = 3, Zanr = klasik, Autor = janeAusten },
            new() { Naslov = "Persuasion", GodinaIzdanja = 1817, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = janeAusten },
            new() { Naslov = "Emma", GodinaIzdanja = 1815, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 4, Zanr = klasik, Autor = janeAusten },
            new() { Naslov = "Sense and Sensibility", GodinaIzdanja = 1811, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 1, Zanr = klasik, Autor = janeAusten },
            new() { Naslov = "Northanger Abbey", GodinaIzdanja = 1817, UkupnoPrimeraka = 2, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = janeAusten },
            new() { Naslov = "Mansfield Park", GodinaIzdanja = 1814, UkupnoPrimeraka = 2, SlobodnoPrimeraka = 1, Zanr = klasik, Autor = janeAusten },

            new() { Naslov = "Harry Potter and the Philosopher's Stone", GodinaIzdanja = 1997, UkupnoPrimeraka = 6, SlobodnoPrimeraka = 2, Zanr = fantastika, Autor = jkRowling },
            new() { Naslov = "Harry Potter and the Chamber of Secrets", GodinaIzdanja = 1998, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 3, Zanr = fantastika, Autor = jkRowling },
            new() { Naslov = "Harry Potter and the Prisoner of Azkaban", GodinaIzdanja = 1999, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 1, Zanr = fantastika, Autor = jkRowling },
            new() { Naslov = "Harry Potter and the Goblet of Fire", GodinaIzdanja = 2000, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = fantastika, Autor = jkRowling },
            new() { Naslov = "Harry Potter and the Order of the Phoenix", GodinaIzdanja = 2003, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 4, Zanr = fantastika, Autor = jkRowling },
            new() { Naslov = "Harry Potter and the Half-Blood Prince", GodinaIzdanja = 2005, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = fantastika, Autor = jkRowling },
            new() { Naslov = "Harry Potter and the Deathly Hallows", GodinaIzdanja = 2007, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 0, Zanr = fantastika, Autor = jkRowling },

            new() { Naslov = "A Thousand Splendid Suns", GodinaIzdanja = 2007, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = drama, Autor = khaledHosseini },
            new() { Naslov = "The Alchemist", GodinaIzdanja = 1988, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 3, Zanr = filozofska, Autor = pauloCoelho },
            new() { Naslov = "Manual of the Warrior of Light", GodinaIzdanja = 1997, UkupnoPrimeraka = 2, SlobodnoPrimeraka = 2, Zanr = filozofska, Autor = pauloCoelho },

            new() { Naslov = "If He Had Been with Me", GodinaIzdanja = 2013, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 1, Zanr = romansa, Autor = lauraNowlin },
            new() { Naslov = "If Only I Had Told Her", GodinaIzdanja = 2024, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 3, Zanr = romansa, Autor = lauraNowlin },
            new() { Naslov = "It Ends with Us", GodinaIzdanja = 2016, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 2, Zanr = romansa, Autor = colleenHoover },
            new() { Naslov = "Verity", GodinaIzdanja = 2018, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 0, Zanr = triler, Autor = colleenHoover },

            new() { Naslov = "The Hunger Games", GodinaIzdanja = 2008, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 2, Zanr = distopija, Autor = suzanneCollins },
            new() { Naslov = "Catching Fire", GodinaIzdanja = 2009, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 3, Zanr = distopija, Autor = suzanneCollins },
            new() { Naslov = "Mockingjay", GodinaIzdanja = 2010, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = distopija, Autor = suzanneCollins },
            new() { Naslov = "The Ballad of Songbirds and Snakes", GodinaIzdanja = 2020, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 1, Zanr = distopija, Autor = suzanneCollins },

            new() { Naslov = "The Waves", GodinaIzdanja = 1931, UkupnoPrimeraka = 2, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = virginiaWoolf },
            new() { Naslov = "Anna Karenina", GodinaIzdanja = 1878, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = leoTolstoy },
            new() { Naslov = "Crime and Punishment", GodinaIzdanja = 1866, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 3, Zanr = klasik, Autor = fyodorDostoevsky },
            new() { Naslov = "Notes from Underground", GodinaIzdanja = 1864, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 3, Zanr = klasik, Autor = fyodorDostoevsky },
            new() { Naslov = "The Idiot", GodinaIzdanja = 1869, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 1, Zanr = klasik, Autor = fyodorDostoevsky },
            new() { Naslov = "White Nights", GodinaIzdanja = 1848, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = fyodorDostoevsky },

            new() { Naslov = "Animal Farm", GodinaIzdanja = 1945, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 4, Zanr = distopija, Autor = georgeOrwell },
            new() { Naslov = "The Metamorphosis", GodinaIzdanja = 1915, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = franzKafka },
            new() { Naslov = "Romeo and Juliet", GodinaIzdanja = 1597, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 3, Zanr = drama, Autor = williamShakespeare },
            new() { Naslov = "Hamlet", GodinaIzdanja = 1603, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 2, Zanr = drama, Autor = williamShakespeare },
            new() { Naslov = "Frankenstein", GodinaIzdanja = 1818, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 3, Zanr = horor, Autor = maryShelley },

            new() { Naslov = "Divine Rivals", GodinaIzdanja = 2023, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 1, Zanr = fantastika, Autor = rebeccaRoss },
            new() { Naslov = "Better Than the Movies", GodinaIzdanja = 2021, UkupnoPrimeraka = 3, SlobodnoPrimeraka = 2, Zanr = romansa, Autor = lynnPainter },
            new() { Naslov = "Romancing Mister Bridgerton", GodinaIzdanja = 2002, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = romansa, Autor = juliaQuinn },
            new() { Naslov = "The Viscount Who Loved Me", GodinaIzdanja = 2000, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 3, Zanr = romansa, Autor = juliaQuinn },
            new() { Naslov = "The Love Hypothesis", GodinaIzdanja = 2021, UkupnoPrimeraka = 5, SlobodnoPrimeraka = 1, Zanr = romansa, Autor = aliHazelwood },
            new() { Naslov = "People We Meet on Vacation", GodinaIzdanja = 2021, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = romansa, Autor = emilyHenry },
            new() { Naslov = "Beach Read", GodinaIzdanja = 2020, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 4, Zanr = romansa, Autor = emilyHenry },
            new() { Naslov = "Little Women", GodinaIzdanja = 1868, UkupnoPrimeraka = 4, SlobodnoPrimeraka = 2, Zanr = klasik, Autor = louisaMayAlcott }
        };

        await context.Knjige.AddRangeAsync(knjige);
        await context.SaveChangesAsync();
    }
}