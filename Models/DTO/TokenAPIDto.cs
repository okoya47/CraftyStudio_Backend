namespace API_CRAFTISTIC.Models.DTO
{
    public class TokenAPIDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;

        public string Message {  get; set; } = string.Empty;
    }
}
