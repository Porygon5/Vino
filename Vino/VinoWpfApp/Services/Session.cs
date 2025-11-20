using VinoTransverse.Dto;

namespace VinoWpf
{
    public static class Session
    {
        public static string? Token { get; set; }
        public static LoginResponseDto? UserInfo { get; set; }

        public static bool IsConnected => !string.IsNullOrEmpty(Token);
    }
}
