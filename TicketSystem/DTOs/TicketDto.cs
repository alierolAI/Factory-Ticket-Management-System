using System;
using System.ComponentModel.DataAnnotations; // [Required] için

namespace TicketSystem.DTOs
{
    // Ticket oluşturma ve güncelleme için kullanılacak DTO
    public class TicketDto
    {
        public int? Id { get; set; }
        [Required]
        public string? Title { get; set; } // <<<--- Buradaki soru işareti Title'ın null olabileceğini gösterir

        [Required]
        public string? Description { get; set; } // <<<--- Buradaki soru işareti Description'ın null olabileceğini gösterir

        public DateTime CreatedDate { get; set; }
        public string? Status { get; set; }
        public string? ApplicationUserId { get; set; }

        [Required] // <<<--- BU SATIRI EKLEYİN
        public string Department { get; set; } // <<<--- SORU İŞARETİNİ KALDIRIN

        [Required] // <<<--- BU SATIRI EKLEYİN
        public string? Priority { get; set; }
    }
}