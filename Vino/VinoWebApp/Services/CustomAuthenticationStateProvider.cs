using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace VinoWebApp.Services
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private const string TOKEN_KEY = "authToken";
        private readonly IJSRuntime _jsRuntime;

        public CustomAuthenticationStateProvider(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // Récupérer le token depuis sessionStorage
            var token = await GetTokenAsync();

            // Si il n'y a pas de token, l'utilisateur est anonyme.
            if (string.IsNullOrEmpty(token))
            {
                var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
                return new AuthenticationState(anonymous);
            }

            // Si le token est présent, on le décode pour extraire les informations de l'utilisateur.
            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }

        // Décode le token JWT pour extraire les claims (userId, email, role etc).
        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();

            // On utilise JwtSecurityTokenHandler pour décoder le token.
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);

            // On extrait les claims du token.
            claims.AddRange(token.Claims);

            // Le JWT utilise "role" mais Blazor cherche un claim "http://schemas.microsoft.com/ws/2008/06/identity/claims/role".
            var roleClaim = token.Claims.FirstOrDefault(c => c.Type == "role");
            if (roleClaim != null)
            {
                // On ajoute une version compatible avec Blazor.
                claims.Add(new Claim(ClaimTypes.Role, roleClaim.Value));
            }

            return claims;
        }

        // Après une connexion réussie
        public async Task MarkUserAsAuthenticated(string token)
        {
            // Sauvegarder le token dans sessionStorage
            await SetTokenAsync(token);

            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsIdentity(claims, "jwt");
            var user = new ClaimsPrincipal(identity);

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        // Lors de la déconnexion
        public async Task MarkUserAsLoggedOut()
        {
            // Supprimer le token de sessionStorage
            await RemoveTokenAsync();

            var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
        }

        // Méthodes pour interagir avec sessionStorage
        private async Task<string?> GetTokenAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", TOKEN_KEY);
            }
            catch
            {
                return null;
            }
        }

        private async Task SetTokenAsync(string token)
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", TOKEN_KEY, token);
        }

        private async Task RemoveTokenAsync()
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", TOKEN_KEY);
        }
    }
}