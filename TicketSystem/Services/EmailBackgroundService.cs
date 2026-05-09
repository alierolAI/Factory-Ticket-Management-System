using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;
using MailKit.Net.Imap;
using MailKit.Search; // SearchQuery için ekledik
using MimeKit;
using Microsoft.Extensions.Configuration;
using System;
using TicketSystem.Data;
using TicketSystem.Models; // ApplicationUser ve Ticket için ekledik
using Microsoft.Extensions.DependencyInjection; // IServiceScopeFactory için ekledik
using Microsoft.EntityFrameworkCore; // FirstOrDefaultAsync için ekledik
using MailKit; // FolderAccess için
using MailKit.Security; // SecureSocketOptions için
using System.Linq; // OrderByDescending ve Take için ekledik

namespace TicketSystem.Services
{
    public class EmailBackgroundService : BackgroundService
    {
        private readonly ILogger<EmailBackgroundService> _logger;
        private readonly IServiceScopeFactory _scopeFactory; // <<<--- BU SATIRI EKLEYİN
        private readonly IConfiguration _configuration;

        public EmailBackgroundService(ILogger<EmailBackgroundService> logger, IServiceScopeFactory scopeFactory, IConfiguration configuration) // <<<--- CONSTRUCTOR'I GÜNCELLEYİN
        {
            _logger = logger;
            _scopeFactory = scopeFactory; // <<<--- BU ATAMAYI EKLEYİN
            _configuration = configuration;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Email Background Service running at: {time}", DateTimeOffset.Now);

                // Her döngüde yeni bir scope oluştur
                using (var scope = _scopeFactory.CreateScope()) // <<<--- BU SATIRI EKLEYİN
                {
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); // <<<--- DB CONTEXT'İ BU ŞEKİLDE ALIN
                    var emailSenderService = scope.ServiceProvider.GetRequiredService<EmailSenderService>(); // <<<--- EMAILSENDERSERVICE'İ BU ŞEKİLDE ALIN

                    var imapSettings = _configuration.GetSection("ImapSettings");
                    var imapServer = imapSettings["Server"];
                    var imapPort = int.Parse(imapSettings["Port"] ?? "993");
                    var imapUseSsl = bool.Parse(imapSettings["UseSsl"] ?? "true");
                    var imapUsername = imapSettings["Username"];
                    var imapPassword = imapSettings["Password"];

                    if (string.IsNullOrEmpty(imapServer) || string.IsNullOrEmpty(imapUsername) || string.IsNullOrEmpty(imapPassword))
                    {
                        _logger.LogError("IMAP server, username or password not configured in appsettings.json. Please check your appsettings.json file.");
                        await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                        continue;
                    }

                    try
                    {
                        using (var client = new ImapClient())
                        {
                            SecureSocketOptions socketOptions = imapUseSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.None;

                            await client.ConnectAsync(imapServer, imapPort, socketOptions, stoppingToken);
                            await client.AuthenticateAsync(imapUsername, imapPassword, stoppingToken);

                            var inbox = client.Inbox;
                            await inbox.OpenAsync(MailKit.FolderAccess.ReadWrite, stoppingToken);

                            var allUnreadUids = await inbox.SearchAsync(MailKit.Search.SearchQuery.NotSeen, stoppingToken);
                            var recentUnreadUids = allUnreadUids.OrderByDescending(uid => uid.Id).Take(10).ToList();

                            _logger.LogInformation($"Found {allUnreadUids.Count} unread messages in total. Processing the latest {recentUnreadUids.Count} messages.");

                            foreach (var uid in recentUnreadUids)
                            {
                                var message = await inbox.GetMessageAsync(uid, stoppingToken);
                                _logger.LogInformation($"Processing email: {message.Subject}");

                                // CreateTicketFromEmail çağrısı güncellendi
                                await CreateTicketFromEmail(message, context, _configuration, emailSenderService); // <<<--- BU SATIR DEĞİŞMEDİ, ÖNCEKİ KODUNUZDA ZATEN BÖYLEYDİ

                                // İşlenen mesajı okunmuş olarak işaretle
                                await inbox.SetFlagsAsync(new[] { uid }, MailKit.MessageFlags.Seen, true, stoppingToken);
                            }

                            await client.DisconnectAsync(true, stoppingToken);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error in Email Background Service: {Message}", ex.Message);
                    }
                } // Scope burada kapanır
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }

        // CreateTicketFromEmail metodunun tanımı (değişmedi, sadece doğruluğunu kontrol edin)
        private async Task CreateTicketFromEmail(MimeMessage message, ApplicationDbContext context, IConfiguration configuration, EmailSenderService emailSenderService)
        {
            var acceptedDomain = configuration["DepartmentEmails:AcceptedDomain"];
            var itEmailKey = configuration["DepartmentEmails:IT"];
            var accountingEmailKey = configuration["DepartmentEmails:Accounting"];
            var hrEmailKey = configuration["DepartmentEmails:HR"];
            var defaultNotificationEmail = configuration["DepartmentEmails:DefaultNotification"];

            var senderMailbox = message.From.Mailboxes.FirstOrDefault();
            var senderEmail = senderMailbox?.Address;
            var senderName = senderMailbox?.Name;

            if (string.IsNullOrEmpty(senderEmail) || !(acceptedDomain == null || senderEmail.EndsWith(acceptedDomain, StringComparison.OrdinalIgnoreCase)))
            {
                _logger.LogWarning($"Email from '{senderEmail}' ignored. Not from an accepted domain '{acceptedDomain}'.");
                return;
            }

            ApplicationUser? user = null;
            if (!string.IsNullOrEmpty(senderEmail))
            {
                user = await context.Users.FirstOrDefaultAsync(u => u.Email == senderEmail);
            }

            string? ticketDepartment = null;
            string? notificationEmailAddress = defaultNotificationEmail;

            var recipientEmails = message.To.Mailboxes.Select(m => m.Address.ToLowerInvariant()).ToList();

            if (recipientEmails.Contains(itEmailKey?.ToLowerInvariant() ?? ""))
            {
                ticketDepartment = "IT";
                notificationEmailAddress = itEmailKey;
            }
            else if (recipientEmails.Contains(accountingEmailKey?.ToLowerInvariant() ?? ""))
            {
                ticketDepartment = "Accounting";
                notificationEmailAddress = accountingEmailKey;
            }
            else if (recipientEmails.Contains(hrEmailKey?.ToLowerInvariant() ?? ""))
            {
                ticketDepartment = "Human Resources";
                notificationEmailAddress = hrEmailKey;
            }
            else if (user != null && !string.IsNullOrEmpty(user.Department))
            {
                ticketDepartment = user.Department;
            }

            string? ticketPriority = null;

            var subject = message.Subject?.ToLowerInvariant() ?? "";
            var body = message.TextBody?.ToLowerInvariant() ?? "";

            if (subject.Contains("acil") || subject.Contains("urgent") || body.Contains("acil") || body.Contains("urgent") ||
                subject.Contains("kritik") || subject.Contains("critical") || body.Contains("kritik") || body.Contains("critical"))
            {
                ticketPriority = "High";
            }
            else if (subject.Contains("düşük öncelik") || subject.Contains("low priority") || body.Contains("düşük öncelik") || body.Contains("low priority"))
            {
                ticketPriority = "Low";
            }

            var ticket = new Ticket
            {
                Title = message.Subject,
                Description = !string.IsNullOrEmpty(message.TextBody) ? message.TextBody :
                              (!string.IsNullOrEmpty(message.HtmlBody) ? message.HtmlBody : "E-posta içeriği boş."),
                Status = "New",
                CreatedDate = DateTime.UtcNow,
                ApplicationUserId = user?.Id,
                Department = ticketDepartment,
                Priority = ticketPriority
            };

            context.Tickets.Add(ticket);
            await context.SaveChangesAsync();
            _logger.LogInformation($"New ticket created from email: '{ticket.Title}' (Ticket ID: {ticket.Id}, Department: {ticket.Department ?? "N/A"}, Priority: {ticket.Priority ?? "N/A"})");

            if (!string.IsNullOrEmpty(notificationEmailAddress))
            {
                var notificationSubject = $"Yeni Ticket Oluşturuldu: {ticket.Title}";
                var notificationBody = $@"
                <p>Merhaba,</p>
                <p>Yeni bir destek talebi e-posta aracılığıyla oluşturulmuştur.</p>
                <ul>
                    <li><b>Ticket ID:</b> {ticket.Id}</li>
                    <li><b>Konu:</b> {ticket.Title}</li>
                    <li><b>Açıklama:</b> {ticket.Description}</li>
                    <li><b>Durum:</b> {ticket.Status}</li>
                    <li><b>Oluşturulma Tarihi:</b> {ticket.CreatedDate.ToLocalTime()}</li>
                    <li><b>Departman:</b> {ticket.Department ?? "Belirtilmedi"}</li>
                    <li><b>Öncelik:</b> {ticket.Priority ?? "Belirtilmedi"}</li>
                    <li><b>Gönderen Email:</b> {(string.IsNullOrEmpty(senderEmail) ? "Belirtilmedi" : senderEmail)}</li>
                </ul>
                <p>Lütfen en kısa sürede incelendikten sonra işlem yapın.</p>
                <p>Teşekkürler,</p>
                <p>Ticket Destek Sistemi</p>";

                await emailSenderService.SendEmailAsync(notificationEmailAddress, notificationSubject, notificationBody);
            }
        }
    }
}