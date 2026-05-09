using Microsoft.AspNetCore.Identity; // IdentityUser sınıfı için gerekli

namespace TicketSystem.Models
{
    // IdentityUser sınıfından türeyerek ek özellikler ekliyoruz.
    // Bu sınıf, kullanıcılarınızın ek bilgilerini (Ad, Soyad vb.) tutmak için kullanılacak.
    public class ApplicationUser : IdentityUser
    {
        // Yeni eklenen özellikler
        public string? FirstName { get; set; } // Nullable olarak tanımlandı
        public string? LastName { get; set; }  // Nullable olarak tanımlandı
        public string? Department { get; set; } // <<<--- BU SATIRI EKLEYİN
        // Diğer özel özellikler buraya eklenebilir.
    }
}