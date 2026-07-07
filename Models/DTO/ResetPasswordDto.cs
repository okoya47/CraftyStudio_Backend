namespace API_CRAFTISTIC.Models.DTO
{
    public record ResetPasswordDto
    {
        public string Email { get; set; }
        public string EmailToken { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

    }
}
