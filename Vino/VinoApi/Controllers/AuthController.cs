using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VinoModel.Context;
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
}