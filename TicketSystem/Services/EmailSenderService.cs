using MailKit.Net.Smtp; // Gerekli using
using MimeKit; // Gerekli using
using Microsoft.Extensions.Configuration; // Gerekli using
using Microsoft.Extensions.Logging; // Loglama için gerekli using
using System; // Exception için gerekli using
using System.Threading.Tasks; // Gerekli using

namespace TicketSystem.Services
{
    public class EmailSenderService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailSenderService> _logger; // Loglama için eklenmişti

        public EmailSenderService(IConfiguration configuration, ILogger<EmailSenderService> logger) // Logger constructor'a eklenmişti
        {
            _configuration = configuration;
            _logger = logger; // Logger atanmıştı
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpSettings = _configuration.GetSection("SmtpSettings");
            var smtpServer = smtpSettings["Server"];
            var smtpPort = int.Parse(smtpSettings["Port"] ?? "587");
            var smtpUseSsl = bool.Parse(smtpSettings["UseSsl"] ?? "true");
            var smtpUsername = smtpSettings["Username"];
            var smtpPassword = smtpSettings["Password"];

            // SMTP ayarları eksikse loglama ve çıkış
            if (string.IsNullOrEmpty(smtpServer) || string.IsNullOrEmpty(smtpUsername) || string.IsNullOrEmpty(smtpPassword))
            {
                _logger.LogError("SMTP server, username or password not configured in appsettings.json for EmailSenderService. Please check your appsettings.json file.");
                return; // Ayarlar eksikse çık
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Ticket Destek Sistemi", smtpUsername)); // Gönderen adı ve adresi
                message.To.Add(new MailboxAddress("", toEmail)); // Alıcı adresi
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder { HtmlBody = body };
                message.Body = bodyBuilder.ToMessageBody();

                using (var client = new SmtpClient())
                { 
                    // Bağlantı sırasında SSL/TLS ayarı
                    // Bu kısım en son SSL/TLS hatasını çözmek için değiştirilmişti.
                    // SecureSocketOptions.StartTlsWhenAvailable kullanılıyordu.
                    // Eğer hala sorun yaşanıyorsa, SecureSocketOptions.SslOnConnect denenebilir demiştim.
                    await client.ConnectAsync(smtpServer, smtpPort, MailKit.Security.SecureSocketOptions.StartTlsWhenAvailable);

                    await client.AuthenticateAsync(smtpUsername, smtpPassword);
                    await client.SendAsync(message);
                    await client.DisconnectAsync(true);
                    _logger.LogInformation($"Email sent successfully to {toEmail} with subject: {subject}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email to {toEmail} with subject: {subject}. Error: {ex.Message}");
                // Daha fazla detay için iç hatayı loglayabiliriz
                if (ex.InnerException != null)
                {
                    _logger.LogError(ex.InnerException, $"Inner exception details: {ex.InnerException.Message}");
                }
            }
        }
    }
}