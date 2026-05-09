using Microsoft.AspNetCore.Identity;
using TicketSystem.Models;

namespace TicketSystem.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Test kullanıcısı oluştur
            var testUser = await userManager.FindByEmailAsync("test@example.com");
            if (testUser == null)
            {
                testUser = new ApplicationUser
                {
                    UserName = "test@example.com",
                    Email = "test@example.com",
                    FirstName = "Test",
                    LastName = "User",
                    Department = "IT",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(testUser, "Test123!");
                if (result.Succeeded)
                {
                    Console.WriteLine("Test kullanıcısı oluşturuldu: test@example.com / Test123!");
                }
                else
                {
                    Console.WriteLine("Test kullanıcısı oluşturulamadı:");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"- {error.Description}");
                    }
                }
            }

            // Test ticket'ları oluştur
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            if (!context.Tickets.Any())
            {
                var tickets = new List<Ticket>
                {
                    new Ticket
                    {
                        Title = "Test Ticket 1",
                        Description = "Bu bir test ticket'ıdır.",
                        Status = "New",
                        Priority = "Medium",
                        Department = "IT",
                        CreatedDate = DateTime.UtcNow,
                        ApplicationUserId = testUser?.Id
                    },
                    new Ticket
                    {
                        Title = "Test Ticket 2",
                        Description = "Bu da bir test ticket'ıdır.",
                        Status = "In Progress",
                        Priority = "High",
                        Department = "IT",
                        CreatedDate = DateTime.UtcNow.AddDays(-1),
                        ApplicationUserId = testUser?.Id
                    }
                };

                context.Tickets.AddRange(tickets);
                await context.SaveChangesAsync();
                Console.WriteLine("Test ticket'ları oluşturuldu.");
            }
        }
    }
} 