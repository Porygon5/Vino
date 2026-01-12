using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using VinoModel.Context;
using VinoModel.Entities;
using VinoTransverse.Dto;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly VinoContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(VinoContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        // 1. Recherche par Email
        var user = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null) return Unauthorized("Email ou mot de passe incorrect.");

        // 2. Vérification du hash
        if (!BCrypt.Net.BCrypt.Verify(request.MotDePasse, user.MotDePasse))
        {
            return Unauthorized("Email ou mot de passe incorrect.");
        }

        // 3. Création du Token JWT
        var tokenHandler = new JwtSecurityTokenHandler();
        
        // Récupérer la clé depuis appsettings.json
        var jwtSecretKey = _configuration["JwtSettings:SecretKey"] 
            ?? throw new Exception("JWT Secret Key is missing");
        var key = Encoding.ASCII.GetBytes(jwtSecretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                // On convertit le booléen en role standard pour .NET
                new Claim(ClaimTypes.Role, user.EstAdmin ? "Admin" : "User")
            }),
            Expires = DateTime.UtcNow.AddDays(7), // Durée de validité
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        // 4. Réponse
        return Ok(new LoginResponseDto
        {
            Id = user.Id,
            Nom = user.Nom,
            Prenom = user.Prenom,
            EstAdmin = user.EstAdmin,
            Token = tokenHandler.WriteToken(token)
        });
    }

    [HttpPost("register")]
    public async Task<ActionResult<LoginResponseDto>> Register([FromBody] RegisterRequestDto request)
    {
        // 1. Vérifier si l'email existe déjà (dans clients OU utilisateurs)
        var existingClient = await _context.Clients.FirstOrDefaultAsync(c => c.Email == request.Email);
        var existingUser = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == request.Email);

        if (existingClient != null || existingUser != null)
        {
            return BadRequest("Un compte avec cet email existe déjà.");
        }

        // 2. Créer UNIQUEMENT un Client (qui hérite de Utilisateur)
        var newClient = new Client
        {
            Nom = request.Nom,
            Prenom = request.Prenom,
            Email = request.Email,
            MotDePasse = BCrypt.Net.BCrypt.HashPassword(request.MotDePasse),
            EstAdmin = false, // Les clients ne sont pas admin
            Telephone = request.Telephone ?? string.Empty,
            Adresse = request.Adresse ?? string.Empty,
            CodePostal = request.CodePostal ?? string.Empty,
            Ville = request.Ville ?? string.Empty
        };

        _context.Clients.Add(newClient);
        await _context.SaveChangesAsync();

        // 3. Générer le token JWT
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtSecretKey = _configuration["JwtSettings:SecretKey"]
            ?? throw new Exception("JWT Secret Key is missing");
        var key = Encoding.ASCII.GetBytes(jwtSecretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.NameIdentifier, newClient.Id.ToString()),
            new Claim(ClaimTypes.Email, newClient.Email),
            new Claim(ClaimTypes.Role, "User")
        }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);

        // 4. Retourner la réponse
        return Ok(new LoginResponseDto
        {
            Id = newClient.Id,
            Nom = newClient.Nom,
            Prenom = newClient.Prenom,
            EstAdmin = newClient.EstAdmin,
            Token = tokenHandler.WriteToken(token)
        });
    }
}