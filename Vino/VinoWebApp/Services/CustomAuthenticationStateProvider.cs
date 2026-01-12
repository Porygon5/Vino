using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace VinoWebApp.Services
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {

        // Cl� pour stocker le token JWT.
        private const string TOKEN = "authToken";

        // Token JWT de l'utilisateur courant.
        private string? _currentToken;

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // On r�cup�re le token stock� dans le local storage ou les cookies
            var token = _currentToken;

            // Si il n'y a pas de token, l'utilisateur est anonyme.
            if ( string.IsNullOrEmpty(token) )
            {
                var anonymous = new System.Security.Claims.ClaimsPrincipal(new ClaimsIdentity());
                return Task.FromResult(new AuthenticationState(anonymous));
            }

            // Si le token est pr�sent, on le d�code pour extraire les informations de l'utilisateur.
            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            return Task.FromResult(new AuthenticationState(user));
        }

        // D�code le token JWT pour extraire les claims (userId, email, role etc).
        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();

            // On utilise JwtSecurityTokenHandler pour d�coder le token.
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);

            // On extrait les claims du token.
            claims.AddRange(token.Claims);

            // Le JWT utilise "role" mais Blazor chercher un claim "http://schemas.microsoft.com/ws/2008/06/identity/claims/role".
            var roleClaim = token.Claims.FirstOrDefault(c => c.Type == "role");
            if (roleClaim != null)
            {
                // On ajoute une version compatible avec Blazor.
                claims.Add(new Claim(ClaimTypes.Role, roleClaim.Value));
            }

            return claims;
        }

        // Apr�s une connexion r�ussie
        public void MarkUserAsAuthenticated(string token)
        {
            _currentToken = token;
            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        // Lors de la d�connexion
        public void MarkUserAsLoggedOut()
        {
            _currentToken = null;
            var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
        }
    }
}
