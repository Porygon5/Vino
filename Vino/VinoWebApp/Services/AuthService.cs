using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using VinoTransverse.Dto;

namespace VinoWebApp.Services
{
    // Service qui gère l'authentification (login/logout)
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly CustomAuthenticationStateProvider _authStateProvider;

        public AuthService(
            HttpClient httpClient,
            CustomAuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _authStateProvider = authStateProvider;
            // BaseAddress est déjà configurée dans Program.cs
        }

        // Connecte l'utilisateur avec email et mot de passe
        public async Task<LoginResult> LoginAsync(string email, string password, bool rememberMe)
        {
            try
            {
                // 1. Préparer la requête
                var loginRequest = new
                {
                    Email = email,
                    MotDePasse = password
                };

                // 2. Appeler l'API (BaseAddress est déjà configurée dans Program.cs)
                var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginRequest);

                // 4. Vérifier si la requête a réussi
                if (!response.IsSuccessStatusCode)
                {
                    return new LoginResult { Success = false, ErrorMessage = "Email ou mot de passe incorrect." };
                }

                // 5. Récupérer la réponse (avec le token JWT)
                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

                if (loginResponse == null || string.IsNullOrEmpty(loginResponse.Token))
                {
                    return new LoginResult { Success = false, ErrorMessage = "Erreur lors de la connexion." };
                }

                // 6. Enregistrer le token dans le AuthenticationStateProvider
                await _authStateProvider.MarkUserAsAuthenticated(loginResponse.Token, rememberMe);

                // 7. Retourner le succès
                return new LoginResult
                {
                    Success = true,
                    User = loginResponse
                };
            }
            catch (Exception ex)
            {
                return new LoginResult
                {
                    Success = false,
                    ErrorMessage = $"Erreur de connexion : {ex.Message}"
                };
            }
        }

        // Déconnecte l'utilisateur
        public async Task Logout()
        {
            await _authStateProvider.MarkUserAsLoggedOut();
        }

        public async Task<LoginResult> RegisterAsync(
            string nom,
            string prenom,
            string email,
            string password,
            string? adresse = null,
            string? codePostal = null,
            string? ville = null,
            string? telephone = null)
        {
            try
            {
                var registerRequest = new RegisterRequestDto
                {
                    Nom = nom,
                    Prenom = prenom,
                    Email = email,
                    MotDePasse = password,
                    Adresse = adresse,
                    CodePostal = codePostal,
                    Ville = ville,
                    Telephone = telephone
                };

                // BaseAddress est déjà configurée dans Program.cs
                var response = await _httpClient.PostAsJsonAsync("api/Auth/register", registerRequest);

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    return new LoginResult { Success = false, ErrorMessage = errorContent };
                }

                var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponseDto>();

                if (loginResponse == null || string.IsNullOrEmpty(loginResponse.Token))
                {
                    return new LoginResult { Success = false, ErrorMessage = "Erreur lors de la création du compte." };
                }

                // Connecter automatiquement l'utilisateur
                await _authStateProvider.MarkUserAsAuthenticated(loginResponse.Token, false);

                return new LoginResult
                {
                    Success = true,
                    User = loginResponse
                };
            }
            catch (Exception ex)
            {
                return new LoginResult
                {
                    Success = false,
                    ErrorMessage = $"Erreur : {ex.Message}"
                };
            }
        }
    }

    // Résultat du login
    public class LoginResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public LoginResponseDto? User { get; set; }
    }
}