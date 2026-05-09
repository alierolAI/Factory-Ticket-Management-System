using Microsoft.EntityFrameworkCore;
using TicketSystem.Models; // Ticket ve ApplicationUser modelleri için gerekli
using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // IdentityDbContext için bu using gereklidir

namespace TicketSystem.Data
{
    // ApplicationDbContext'i artık IdentityDbContext'ten miras alıyoruz.
    // Generic parametre olarak kendi ApplicationUser sınıfımızı veriyoruz.
    // Bu, Identity'nin kullanıcı, rol, vs. tablolarını veritabanına eklemesini sağlar.
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Ticket modeliniz için DbSet hala burada olmalı
        public DbSet<Ticket> Tickets { get; set; }

        // OnModelCreating metodunu, modellerin veritabanı ile eşleşmesini daha detaylı yapılandırmak için kullanırız.
        // Bu metot, EF Core'un tabloları ve ilişkileri nasıl oluşturacağını belirlemek için kullanılır.
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Temel IdentityDbContext'in tablolarını (AspNetUsers, AspNetRoles vb.) doğru şekilde oluşturması için
            // base metodu çağrılmalıdır. Bu satırı UNUTMAYIN!
            base.OnModelCreating(builder);

            // Ticket ve ApplicationUser arasındaki bire-çok ilişkiyi EF Core'a bildiriyoruz.
            // Bir biletin bir kullanıcısı vardır, bir kullanıcı ise birden fazla bilet açabilir.
            builder.Entity<Ticket>()
                .HasOne(t => t.ApplicationUser)      // Bir biletin bir ApplicationUser'ı vardır
                .WithMany()                          // Bir ApplicationUser'ın birçok Ticket'ı olabilir
                .HasForeignKey(t => t.ApplicationUserId) // Ticket sınıfındaki ApplicationUserId alanı Foreign Key'dir
                .OnDelete(DeleteBehavior.Restrict); // Opsiyonel: Kullanıcı (ApplicationUser) silindiğinde,
                                                    // ilişkili biletlerin silinmesini engeller.
                                                    // Bu, istenmeyen veri kaybını önlemek için genellikle iyi bir pratiktir.
                                                    // Eğer kullanıcı silindiğinde biletlerinin de silinmesini isterseniz,
                                                    // bu satırı tamamen kaldırabilir veya DeleteBehavior.Cascade olarak değiştirebilirsiniz.
        }
    }
}