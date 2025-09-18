namespace e.authapi.Models.DTOs
{
    public class JwtAuthResponseDto
    {
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}