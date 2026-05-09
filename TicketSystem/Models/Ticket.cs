using System;
using System.ComponentModel.DataAnnotations.Schema; // [ForeignKey] için gerekli

namespace TicketSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // Örn: "New", "Assigned", "InProgress", "Resolved", "Closed"
        public DateTime CreatedDate { get; set; }

        // Kullanıcı ile ilişki (Foreign Key)
        public string? ApplicationUserId { get; set; } // Nullable yapıldı
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; } // Navigasyon özelliği

        public string? Department { get; set; } // <<<--- BU SATIRI EKLEYİN (Örn: "IT", "Muhasebe")
        public string? Priority { get; set; }   // <<<--- BU SATIRI EKLEYİN (Örn: "Low", "Medium", "High", "Urgent")
    }
}