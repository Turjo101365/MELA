using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MelaFair.Core.Enums;
using MelaFair.Web.Data;
using MelaFair.Web.Models.Entities;
using MelaFair.Web.Repositories.Implementations;

namespace MelaFair.Tests;

/// <summary>
/// An empty in-memory database per test, with short helpers to fill it
/// </summary>
internal static class TestDb
{
    public static ApplicationDbContext Create() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    public static FairRepository FairRepository(ApplicationDbContext db) =>
        new(db, new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "not used in these tests"
        }).Build(), NullLogger<FairRepository>.Instance);

    public static ApplicationUser User(string name) =>
        new() { Id = name.ToLowerInvariant(), UserName = name, FullName = name, Email = $"{name.ToLowerInvariant()}@example.com" };

    public static Fair Fair(string title, decimal ticketPrice = 50) =>
        new() { Title = title, Location = "Dhaka", StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(2), BaseTicketPrice = ticketPrice };

    public static Stall Stall(Fair fair, string number, bool booked = false) =>
        new() { Fair = fair, StallNumber = number, Price = 1000, IsBooked = booked };

    public static StallBooking Booking(Stall stall, ApplicationUser vendor, decimal paid, PaymentStatus status = PaymentStatus.Paid) =>
        new() { Stall = stall, Fair = stall.Fair, Vendor = vendor, AmountPaid = paid, PaymentStatus = status };
}
