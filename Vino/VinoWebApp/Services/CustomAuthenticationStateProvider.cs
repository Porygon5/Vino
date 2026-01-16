using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using NuGet.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using VinoTransverse.Dto;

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
        public async Task MarkUserAsAuthenticated(string token, bool rememberMe)
        {
            // Sauvegarder le token dans sessionStorage
            await SetTokenAsync(token, rememberMe);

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
        public async Task<string?> GetTokenAsync()
        {
            try
            {
                var token = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", TOKEN_KEY);

                if (token != null)
                    return token;

                token = await _jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", TOKEN_KEY);
                return token;
            }
            catch
            {
                return null;
            }
        }
        public int? GetUserIdFromToken(string token)
        {
            try
            {
                // Méthode 1 : Utiliser JwtSecurityTokenHandler (plus propre)
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);

                var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "nameid");
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId;
                }

                // Fallback : Méthode manuelle si la méthode 1 échoue
                var parts = token.Split('.');
                if (parts.Length != 3) return null;

                var payload = parts[1];
                // Ajouter le padding si nécessaire
                var base64 = payload.Replace('-', '+').Replace('_', '/');
                switch (base64.Length % 4)
                {
                    case 2: base64 += "=="; break;
                    case 3: base64 += "="; break;
                }

                var json = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(base64));
                var claims = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(json);

                if (claims != null && claims.ContainsKey("nameid"))
                {
                    return int.Parse(claims["nameid"].ToString()!);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur décodage token: {ex.Message}");
            }
            return null;
        }
        private async Task SetTokenAsync(string token, bool rememberMe)
        {
            if (rememberMe)
            {
                // Si "Remember Me" est coché, on utilise localStorage
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TOKEN_KEY, token);
            }
            else
            {
                // Sinon, on utilise sessionStorage
                await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", TOKEN_KEY, token);
            }
        }

        private async Task RemoveTokenAsync()
        {
            await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", TOKEN_KEY);
            await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TOKEN_KEY);
        }
    }
}