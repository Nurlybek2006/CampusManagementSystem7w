using CampusManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusManagementSystem.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        if (environment.IsDevelopment())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
            if (pendingMigrations.Any())
                throw new InvalidOperationException(
                    "Дерекқор миграциялары қолданылмаған. Production іске қосылмай тұрып миграцияларды жеке қадаммен орындаңыз.");
        }

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");
        foreach (var role in new[] { "Admin", "Student" })
        {
            if (await roleManager.RoleExistsAsync(role)) continue;
            var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
            if (!roleResult.Succeeded)
            {
                logger.LogError("{Role} рөлін жасау сәтсіз: {Errors}", role,
                    string.Join(", ", roleResult.Errors.Select(error => error.Code)));
            }
        }

        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];
        var createAdmin = environment.IsDevelopment() || configuration.GetValue("SeedAdmin:CreateOnStartup", false);
        if (createAdmin && !string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, DisplayName = "Жүйе әкімшісі" };
                var created = await userManager.CreateAsync(admin, adminPassword);
                if (!created.Succeeded)
                {
                    logger.LogError("Әкімші аккаунтын жасау сәтсіз: {Errors}",
                        string.Join(", ", created.Errors.Select(error => error.Code)));
                    admin = null;
                }
            }

            if (admin is not null && !await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
                if (!roleResult.Succeeded)
                    logger.LogCritical("Әкімшіге рөл беру сәтсіз: {Errors}",
                        string.Join(", ", roleResult.Errors.Select(error => error.Code)));
            }
        }

        if (!environment.IsDevelopment()) return;

        if (!configuration.GetValue("SeedDemoData", false) || await context.Students.AnyAsync()) return;
        var specialties = new[] { "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Ақпараттық жүйелер", "Бағдарламалық инженерия", "Киберқауіпсіздік", "Компьютерлік ғылымдар", "Жасанды интеллект", "Data Science" };
        var firstNames = new[] { "Айдана", "Әлихан", "Дана", "Нұрсұлтан", "Мадина", "Санжар", "Аружан", "Диас", "Жансая", "Ернар", "Назерке", "Арман", "Айсұлу", "Мирас", "Іңкәр", "Бекзат", "Кәусар", "Темірлан", "Амина", "Рауан" };
        var lastNames = new[] { "Серік", "Омаров", "Қасымова", "Ахметов", "Төлеген", "Сағындық", "Жұмабек", "Исабаев", "Нұрбек", "Әбілов", "Мұратова", "Есенов", "Жақып", "Сәрсен", "Қалиева", "Баймұрат", "Смайыл", "Кенже", "Амангелді", "Дәулет" };
        for (var i = 0; i < firstNames.Length; i++)
            context.Students.Add(new Student { FirstName = firstNames[i], LastName = lastNames[i], Specialty = specialties[i % specialties.Length], Email = $"student{i + 1}@campus.local", Course = i % 4 + 1 });
        await context.SaveChangesAsync();
    }
}
