using CampusManagementSystem.Controllers;
using CampusManagementSystem.Data;
using CampusManagementSystem.Models;
using CampusManagementSystem.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace CampusManagementSystem.Tests;

public sealed class Week7RegressionTests
{
    [Fact]
    public async Task ProductionStartup_WithPendingMigrationFailsWithoutApplyingIt()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"campus-pending-{Guid.NewGuid():N}.db");
        var services = BuildIdentityServices(databasePath);
        var environment = new TestEnvironment { EnvironmentName = "Production" };
        var configuration = new ConfigurationBuilder().Build();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            SeedData.InitializeAsync(services, environment, configuration));

        await using (var scope = services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.Empty(await context.Database.GetAppliedMigrationsAsync());
        }
        await services.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(databasePath)) File.Delete(databasePath);
    }

    [Fact]
    public async Task ProductionStartup_WithMigratedDatabaseCreatesRolesButNoDemoStudents()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"campus-ready-{Guid.NewGuid():N}.db");
        var services = BuildIdentityServices(databasePath);
        await using (var migrationScope = services.CreateAsyncScope())
            await migrationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();

        await SeedData.InitializeAsync(
            services,
            new TestEnvironment { EnvironmentName = "Production" },
            new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SeedDemoData"] = "true"
            }).Build());

        await using (var verificationScope = services.CreateAsyncScope())
        {
            var context = verificationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Assert.Equal(2, await context.Roles.CountAsync());
            Assert.Empty(await context.Students.ToListAsync());
        }
        await services.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (File.Exists(databasePath)) File.Delete(databasePath);
    }

    [Theory]
    [InlineData(403)]
    [InlineData(404)]
    [InlineData(500)]
    public void StatusCode_PreservesHttpStatus(int code)
    {
        var controller = new HomeController(null!)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };

        var result = Assert.IsType<ViewResult>(controller.HttpStatusCode(code));

        Assert.Equal(code, controller.Response.StatusCode);
        Assert.Equal(code, result.ViewData["StatusCode"]);
    }

    [Fact]
    public async Task Registration_RoleFailureDeletesLockedAccount()
    {
        var manager = new TestUserManager
        {
            RoleResult = IdentityResult.Failed(new IdentityError { Code = "RoleFailure" }),
            DeleteResult = IdentityResult.Failed(new IdentityError { Code = "DeleteFailure" })
        };
        var controller = new AccountController(manager, null!, NullLogger<AccountController>.Instance);
        var model = ValidRegistration();

        var result = await controller.Register(model);

        Assert.IsType<ViewResult>(result);
        Assert.True(manager.CreatedUser!.LockoutEnabled);
        Assert.Equal(DateTimeOffset.MaxValue, manager.CreatedUser.LockoutEnd);
        Assert.True(manager.DeleteCalled);
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task Registration_UnlockFailureCleansUpAccount()
    {
        var manager = new TestUserManager
        {
            RoleResult = IdentityResult.Success,
            UnlockResult = IdentityResult.Failed(new IdentityError { Code = "UnlockFailure" })
        };
        var controller = new AccountController(manager, null!, NullLogger<AccountController>.Instance);

        var result = await controller.Register(ValidRegistration());

        Assert.IsType<ViewResult>(result);
        Assert.True(manager.UnlockCalled);
        Assert.True(manager.DeleteCalled);
        Assert.False(controller.ModelState.IsValid);
    }

    private static RegisterViewModel ValidRegistration() => new()
    {
        DisplayName = "Test Student",
        Email = "student@example.test",
        Password = "Secure123!",
        ConfirmPassword = "Secure123!"
    };

    private static ServiceProvider BuildIdentityServices(string databasePath)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        return services.BuildServiceProvider();
    }

    private sealed class TestUserManager : UserManager<ApplicationUser>
    {
        public TestUserManager()
            : base(
                new TestUserStore(),
                Microsoft.Extensions.Options.Options.Create(new IdentityOptions()),
                new PasswordHasher<ApplicationUser>(),
                [],
                [],
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                new ServiceCollection().BuildServiceProvider(),
                NullLogger<UserManager<ApplicationUser>>.Instance)
        {
        }

        public IdentityResult RoleResult { get; init; } = IdentityResult.Success;
        public IdentityResult DeleteResult { get; init; } = IdentityResult.Success;
        public IdentityResult UnlockResult { get; init; } = IdentityResult.Success;
        public ApplicationUser? CreatedUser { get; private set; }
        public bool DeleteCalled { get; private set; }
        public bool UnlockCalled { get; private set; }

        public override Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
        {
            CreatedUser = user;
            user.Id = Guid.NewGuid().ToString("N");
            return Task.FromResult(IdentityResult.Success);
        }

        public override Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role)
            => Task.FromResult(RoleResult);

        public override Task<IdentityResult> DeleteAsync(ApplicationUser user)
        {
            DeleteCalled = true;
            return Task.FromResult(DeleteResult);
        }

        public override Task<IdentityResult> SetLockoutEndDateAsync(ApplicationUser user, DateTimeOffset? lockoutEnd)
        {
            UnlockCalled = true;
            if (UnlockResult.Succeeded) user.LockoutEnd = lockoutEnd;
            return Task.FromResult(UnlockResult);
        }
    }

    private sealed class TestUserStore : IUserStore<ApplicationUser>
    {
        public void Dispose() { }
        public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.Id);
        public Task<string?> GetUserNameAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.UserName);
        public Task SetUserNameAsync(ApplicationUser user, string? userName, CancellationToken cancellationToken) { user.UserName = userName; return Task.CompletedTask; }
        public Task<string?> GetNormalizedUserNameAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.NormalizedUserName);
        public Task SetNormalizedUserNameAsync(ApplicationUser user, string? normalizedName, CancellationToken cancellationToken) { user.NormalizedUserName = normalizedName; return Task.CompletedTask; }
        public Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken) => Task.FromResult<ApplicationUser?>(null);
        public Task<ApplicationUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken) => Task.FromResult<ApplicationUser?>(null);
    }

    private sealed class TestEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "Tests";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Testing";
        public string ContentRootPath { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
