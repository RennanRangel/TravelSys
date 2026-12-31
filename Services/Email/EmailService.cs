using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace ProjetoHotelAviao.Services.Email;

public class EmailService : IEmailSender
{
    private readonly EmailOptions _options;
    private readonly ILogger<EmailService> _logger;
    private readonly IHostEnvironment _environment;

    public EmailService(IOptions<EmailOptions> options, ILogger<EmailService> logger, IHostEnvironment environment)
    {
        _options = options.Value;
        _logger = logger;
        _environment = environment;
    }

    public async Task SendPasswordResetAsync(string toEmail, string resetLink)
    {
        if (!_options.Enabled)
        {
            if (_environment.IsDevelopment())
            {
                // DEV ONLY: o link contém o token de redefinição e só pode ser registrado em Development.
                _logger.LogWarning("DEV ONLY: e-mail desabilitado. Link de redefinição de senha para {Email}: {ResetLink}", toEmail, resetLink);
            }
            else
            {
                _logger.LogError("Envio de e-mail desabilitado (Email:Enabled=false). Nenhum e-mail de redefinição foi enviado para {Email}.", toEmail);
            }
            return;
        }

        if (string.IsNullOrWhiteSpace(_options.Host) || string.IsNullOrWhiteSpace(_options.From))
        {
            _logger.LogError("Configuração de SMTP incompleta (Email:Host/Email:From). Nenhum e-mail de redefinição foi enviado para {Email}.", toEmail);
            return;
        }

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(_options.From),
                Subject = "Redefinição de senha - Travel",
                Body = $"Recebemos uma solicitação para redefinir sua senha.\n\n" +
                       $"Use o link abaixo para criar uma nova senha:\n{resetLink}\n\n" +
                       "Se você não solicitou esta alteração, ignore este e-mail.",
                IsBodyHtml = false
            };
            message.To.Add(new MailAddress(toEmail));

            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                EnableSsl = _options.UseSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            if (!string.IsNullOrEmpty(_options.User))
            {
                client.Credentials = new NetworkCredential(_options.User, _options.Password);
            }

            await client.SendMailAsync(message);
            _logger.LogInformation("E-mail de redefinição de senha enviado para {Email}.", toEmail);
        }
        catch (Exception ex)
        {
            // Nunca registrar o link/token no log de falha.
            _logger.LogError(ex, "Falha ao enviar e-mail de redefinição de senha para {Email}.", toEmail);
        }
    }
}
