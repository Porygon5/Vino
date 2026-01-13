using VinoWebApp.Components;
using VinoWebApp.Services;
using MudBlazor.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace VinoWebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddMudServices();

            // Services d'authentification (ancien système - pour compatibilité)
            builder.Services.AddSingleton<AuthenticationService>();
            builder.Services.AddScoped<HttpClientService>();

            // 1. On active l'authentification Blazor.
            builder.Services.AddAuthorizationCore();
            builder.Services.AddCascadingAuthenticationState();

            // 2. On enregistre le AuthenticationStateProvider personnalisé.
            builder.Services.AddScoped<CustomAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
            provider.GetRequiredService<CustomAuthenticationStateProvider>());

            // 3. On enregistre le HttpClient authentifié.
            builder.Services.AddScoped<AuthService>();

            // 4. On configure HttpClient pour les appels API.
            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri("https://localhost:56498/") // URL de l'API
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
