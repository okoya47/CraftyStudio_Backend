using API_CRAFTISTIC.Models.DTO;

namespace API_CRAFTISTIC.UtilityService
{
    public interface IEmailService
    {
        public Task SendEmailAsync(EmailModel email);

    }
}
