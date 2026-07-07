using API_CRAFTISTIC.Models.DTO;
using MailKit.Net.Smtp;
using MimeKit;
using System.Net;
using System.Net.Mail;

namespace API_CRAFTISTIC.UtilityService;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(EmailModel email)
    {
        var emailMessage = new MimeMessage();
        var from = _config["EmailSettings:From"];
        emailMessage.From.Add(new MailboxAddress("CraftStudio Wood Art", from));
        emailMessage.To.Add(new MailboxAddress(email.To, email.To));
        emailMessage.Subject = email.Subject;
        emailMessage.Body = new TextPart(MimeKit.Text.TextFormat.Html)
        {
            Text = string.Format(email.Content)
        };

        using (var client = new MailKit.Net.Smtp.SmtpClient())
        {
            try
            {
            client.CheckCertificateRevocation = false;
            await client.ConnectAsync(_config["EmailSettings:SmtpServer"], 465, true);

            await client.AuthenticateAsync(_config["EmailSettings:From"], _config["EmailSettings:Password"]);
            await client.SendAsync(emailMessage);
            await client.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Email Failed] {ex.Message}");
        }
        finally
        {
            client.Disconnect(true);
            client.Dispose();
        }
        }
    }
}


