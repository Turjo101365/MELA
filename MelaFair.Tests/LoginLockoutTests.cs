using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using MelaFair.Web.Controllers;
using MelaFair.Web.Data;
using MelaFair.Web.Models.Entities;
using MelaFair.Web.Models.ViewModels;

namespace MelaFair.Tests;

public class LoginLockoutTests
{
    private const string Email = "visitor@example.com";
    private const string RightPassword = "Right#Pass1";
    private const int Attempts = 5;

    private static async Task<AccountController> ControllerAsync()
    {
        var name = Guid.NewGuid().ToString();
        var services = new ServiceCollection().AddLogging();
        services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(name));
        services.AddControllersWithViews();
        services.AddIdentity<ApplicationUser, IdentityRole>(options => options.Lockout.MaxFailedAccessAttempts = Attempts)
            .AddEntityFrameworkStores<ApplicationDbContext>();
        var provider = services.BuildServiceProvider();
        var http = new DefaultHttpContext { RequestServices = provider };
        provider.GetRequiredService<IHttpContextAccessor>().HttpContext = http;

        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();
        var created = await users.CreateAsync(new ApplicationUser { UserName = Email, Email = Email, FullName = "Visitor" }, RightPassword);
        Assert.True(created.Succeeded);

        return new AccountController(
            provider.GetRequiredService<SignInManager<ApplicationUser>>(), users,
            provider.GetRequiredService<RoleManager<IdentityRole>>(), NullLogger<AccountController>.Instance,
            null!, new ConfigurationBuilder().Build())
        {
            ControllerContext = new ControllerContext { HttpContext = http }
        };
    }

    // A role the account does not have, so that a right password stops at the role check and needs no cookie.
    private static async Task<string> TryAsync(AccountController controller, string password)
    {
        controller.ModelState.Clear();
        await controller.Login(new LoginViewModel { Email = Email, Password = password, TargetRole = "Admin" });
        return controller.ModelState[string.Empty]!.Errors.Single().ErrorMessage;
    }

    [Fact]
    public async Task Too_many_wrong_passwords_lock_the_account_even_for_the_right_one()
    {
        var controller = await ControllerAsync();
        for (var i = 1; i < Attempts; i++)
        {
            Assert.StartsWith("Invalid password", await TryAsync(controller, "Wrong#Pass1"));
        }

        Assert.Equal(AccountController.LockedOutMessage, await TryAsync(controller, "Wrong#Pass1"));
        Assert.Equal(AccountController.LockedOutMessage, await TryAsync(controller, RightPassword));
    }

    [Fact]
    public async Task A_right_password_starts_the_count_again()
    {
        var controller = await ControllerAsync();
        for (var round = 0; round < 2; round++)
        {
            for (var i = 1; i < Attempts; i++)
            {
                await TryAsync(controller, "Wrong#Pass1");
            }

            Assert.StartsWith("Access Denied", await TryAsync(controller, RightPassword));
        }
    }
}
