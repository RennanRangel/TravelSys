namespace ProjetoHotelAviao.Services.Email;

public interface IEmailSender
{
    Task SendPasswordResetAsync(string toEmail, string resetLink);
}
