using System.Net.Http.Headers;

namespace VinoWebApp.Services;

public class AuthenticationService
{
    private string? _jwtToken;

    public string? JwtToken
    {
        get => _jwtToken;
        set => _jwtToken = value;
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_jwtToken);

    public void SetToken(string token)
    {
        _jwtToken = token;
    }

    public void ClearToken()
    {
        _jwtToken = null;
    }

    public AuthenticationHeaderValue GetAuthorizationHeader()
    {
        return new AuthenticationHeaderValue("Bearer", _jwtToken);
    }
}