using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Biblioteka.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Biblioteka.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AplikacijskiKorisnik> _userManager;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<AplikacijskiKorisnik> userManager,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var postojeći = await _userManager.FindByEmailAsync(request.Email);
        if (postojeći is not null)
        {
            return BadRequest("Korisnik sa ovim email-om već postoji.");
        }

        var korisnik = new AplikacijskiKorisnik
        {
            UserName = request.Email,
            Email = request.Email,
            Ime = request.Ime,
            Prezime = request.Prezime
        };

        var rezultat = await _userManager.CreateAsync(korisnik, request.Password);
        if (!rezultat.Succeeded)
        {
            return BadRequest(rezultat.Errors.Select(e => e.Description));
        }

        return Ok(new { poruka = "Korisnik je uspešno registrovan." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var korisnik = await _userManager.FindByEmailAsync(request.Email);
        if (korisnik is null)
        {
            return Unauthorized("Neispravan email ili lozinka.");
        }

        var lozinkaIspravna = await _userManager.CheckPasswordAsync(korisnik, request.Password);
        if (!lozinkaIspravna)
        {
            return Unauthorized("Neispravan email ili lozinka.");
        }

        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("Nije podešen Jwt:Key.");
        var issuer = jwtSection["Issuer"];
        var audience = jwtSection["Audience"];
        var expireMinutes = int.TryParse(jwtSection["ExpireMinutes"], out var mins) ? mins : 120;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, korisnik.Id),
            new(JwtRegisteredClaimNames.Email, korisnik.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("ime", korisnik.Ime),
            new("prezime", korisnik.Prezime)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new
        {
            token = tokenString,
            istek = expiresAt,
            email = korisnik.Email,
            ime = korisnik.Ime,
            prezime = korisnik.Prezime
        });
    }
}

public record RegisterRequest(string Ime, string Prezime, string Email, string Password);
public record LoginRequest(string Email, string Password);