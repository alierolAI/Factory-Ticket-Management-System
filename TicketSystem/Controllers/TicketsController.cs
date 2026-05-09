using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;
using TicketSystem.Models;
using TicketSystem.DTOs; // DTO'lar için
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq; // Select için
using TicketSystem.Services; // EmailSenderService için
using Microsoft.Extensions.Configuration; // IConfiguration için
using TicketSystem.Services; // EmailSenderService sınıfının bulunduğu namespace
using Microsoft.AspNetCore.Authorization; // <<-- Bu using'i ekleyin
// ... diğer using'ler

namespace TicketSystem.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailSenderService _emailSenderService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<TicketsController> _logger; // <<<--- BURAYI EKLEYİN

        public TicketsController(ApplicationDbContext context, EmailSenderService emailSenderService, IConfiguration configuration, ILogger<TicketsController> logger) // <<<--- BURAYI DA EKLEYİN
        {
            _context = context;
            _emailSenderService = emailSenderService;
            _configuration = configuration;
            _logger = logger; // <<<--- VE BURAYI
        }

        // TicketsController.cs dosyasındaki GetTickets metodu
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketDto>>> GetTickets()
        {
            if (_context.Tickets == null)
            {
                return NotFound("Tickets DbSet is null.");
            }

            // Giriş yapan kullanıcının departmanını token'dan al
            var userDepartment = User.FindFirst("department")?.Value;

            // Eğer token'da departman bilgisi yoksa, tüm ticketları göster (test için)
            // Production'da bu kontrol daha katı olabilir
            var query = _context.Tickets.AsQueryable();
            
            if (!string.IsNullOrEmpty(userDepartment))
            {
                // Departmana göre filtreleme yap
                query = query.Where(t => t.Department == userDepartment);
            }

            var filteredTickets = await query
                .OrderByDescending(t => t.CreatedDate)
                .Select(t => new TicketDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    Status = t.Status,
                    ApplicationUserId = t.ApplicationUserId,
                    Department = t.Department,
                    Priority = t.Priority,
                    CreatedDate = t.CreatedDate
                })
                .ToListAsync();

            return filteredTickets;
        }

        // GET: api/Tickets/5 (ID'si 5 olan bileti getirir)
        [HttpGet("{id}")]
        public async Task<ActionResult<TicketDto>> GetTicket(int id)
        {
            if (_context.Tickets == null)
            {
                return NotFound("Tickets DbSet is null.");
            }
            var ticket = await _context.Tickets
                                        .Where(t => t.Id == id)
                                        .Select(t => new TicketDto
                                        {
                                            Id = t.Id,
                                            Title = t.Title,
                                            Description = t.Description,
                                            Status = t.Status,
                                            ApplicationUserId = t.ApplicationUserId,
                                            Department = t.Department,
                                            Priority = t.Priority
                                        })
                                        .FirstOrDefaultAsync();

            if (ticket == null)
            {
                return NotFound();
            }

            return ticket;
        }

        // POST: api/Tickets (Yeni bilet oluşturur)
        [HttpPost]
        public async Task<ActionResult<TicketDto>> PostTicket([FromBody] TicketDto ticketDto)
        {
            if (_context.Tickets == null)
            {
                return Problem("Entity set 'ApplicationDbContext.Tickets' is null.");
            }

            // Manuel girişte Priority'nin boş olmaması gerektiğini varsayalım
            // Eğer ticketDto.Priority boşsa veya null ise, burada bir kontrol yapabiliriz.
            // Örneğin:
            if (string.IsNullOrEmpty(ticketDto.Priority))
            {
                return BadRequest("Priority must be specified for manual ticket creation.");
            }

            // DTO'dan Ticket modeline dönüştürme
            var ticket = new Ticket
            {
                Title = ticketDto.Title,
                Description = ticketDto.Description,
                Status = ticketDto.Status ?? "New", // Eğer DTO'da Status yoksa "New" varsayılan değer
                CreatedDate = DateTime.UtcNow,
                ApplicationUserId = ticketDto.ApplicationUserId,
                Department = ticketDto.Department,
                Priority = ticketDto.Priority // Artık burada null kontrolü yapmıyoruz, çünkü yukarıda zorunlu kıldık veya DTO'dan gelecek.
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            // 5. Yeni oluşturulan ticket için otomatik bildirim gönder (manuel girişte)
            var defaultNotificationEmail = _configuration["DepartmentEmails:DefaultNotification"];
            var targetDepartmentEmail = _configuration[$"DepartmentEmails:{ticket.Department}"]; // Ticket'ın departmanına özel mail var mı?

            string notificationEmailAddress = defaultNotificationEmail;
            if (!string.IsNullOrEmpty(targetDepartmentEmail))
            {
                notificationEmailAddress = targetDepartmentEmail; // Departmana özel mail adresi varsa onu kullan
            }
            else if (string.IsNullOrEmpty(notificationEmailAddress)) // Default da yoksa
            {
                _logger.LogWarning("No default notification email configured for tickets controller.");
            }


            if (!string.IsNullOrEmpty(notificationEmailAddress))
            {
                var notificationSubject = $"Yeni Ticket Oluşturuldu (Manuel): {ticket.Title}";
                var notificationBody = $@"
            <p>Merhaba,</p>
            <p>Manuel olarak yeni bir destek talebi oluşturulmuştur.</p>
            <ul>
                <li><b>Ticket ID:</b> {ticket.Id}</li>
                <li><b>Konu:</b> {ticket.Title}</li>
                <li><b>Açıklama:</b> {ticket.Description}</li>
                <li><b>Durum:</b> {ticket.Status}</li>
                <li><b>Oluşturulma Tarihi:</b> {ticket.CreatedDate.ToLocalTime()}</li>
                <li><b>Departman:</b> {ticket.Department ?? "Belirtilmedi"}</li>
                <li><b>Öncelik:</b> {ticket.Priority ?? "Belirtilmedi"}</li>
                <li><b>Oluşturan Kullanıcı ID:</b> {ticket.ApplicationUserId ?? "Bilgi Yok"}</li>
            </ul>
            <p>Lütfen en kısa sürede incelendikten sonra işlem yapın.</p>
            <p>Teşekkürler,</p>
            <p>Ticket Destek Sistemi</p>
        ";
                await _emailSenderService.SendEmailAsync(notificationEmailAddress, notificationSubject, notificationBody);
            }

            // Oluşturulan ticket'ı DTO olarak döndür
            return CreatedAtAction("GetTicket", new { id = ticket.Id }, new TicketDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                ApplicationUserId = ticket.ApplicationUserId,
                Department = ticket.Department,
                Priority = ticket.Priority
            });
        }

        // PUT: api/Tickets/5 (Mevcut bileti günceller)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTicket(int id, [FromBody] TicketDto ticketDto)
        {
            if (id != ticketDto.Id)
            {
                return BadRequest("Ticket ID mismatch.");
            }

            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            // DTO'dan gelen verilerle Ticket modelini güncelle
            ticket.Title = ticketDto.Title;
            ticket.Description = ticketDto.Description;
            ticket.Status = ticketDto.Status ?? ticket.Status; // Eğer DTO'da yoksa mevcut değeri koru
            ticket.ApplicationUserId = ticketDto.ApplicationUserId ?? ticket.ApplicationUserId;
            ticket.Department = ticketDto.Department ?? ticket.Department;
            ticket.Priority = ticketDto.Priority ?? ticket.Priority;

            _context.Entry(ticket).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TicketExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Tickets/5 (Bileti siler)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTicket(int id)
        {
            if (_context.Tickets == null)
            {
                return NotFound();
            }
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TicketExists(int id)
        {
            return (_context.Tickets?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}