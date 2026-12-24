using MelaFair.Web.Data;
using MelaFair.Web.Models.Entities;
using MelaFair.Web.Services;

namespace MelaFair.Tests;

public class AdminPassReportTests
{
    private readonly ApplicationDbContext _db = TestDb.Create();
    private readonly AdminPassReport _report;
    private readonly Fair _pohela = TestDb.Fair("Pohela Boishakh");
    private readonly Fair _books = TestDb.Fair("Book Fair", ticketPrice: 20);

    public AdminPassReportTests()
    {
        _report = new AdminPassReport(_db, TestDb.FairRepository(_db));

        var today = Day(_pohela, 0, sold: 80);
        _db.AddRange(today, Day(_pohela, 1, sold: 20), Day(_books, 0, sold: 0));
        _db.AddRange(Ticket(today, "MELA-1", "Nadia", 50, minutesAgo: 10), Ticket(today, "MELA-2", "Karim", 45, minutesAgo: 1));
        _db.SaveChanges();
    }

    private static FairDay Day(Fair fair, int offset, int sold) =>
        new() { Fair = fair, Date = DateTime.Today.AddDays(offset), DailyCapacity = 100, TicketsSold = sold };

    private static Ticket Ticket(FairDay day, string code, string visitor, decimal paid, int minutesAgo) =>
        new() { Fair = day.Fair, FairDay = day, TicketCode = code, Visitor = TestDb.User(visitor), PricePaid = paid, PurchaseDate = DateTime.UtcNow.AddMinutes(-minutesAgo) };

    [Fact]
    public async Task WithoutFilters_AddsUpEveryDay()
    {
        var vm = await _report.BuildAsync();

        Assert.Equal((3, 300, 100), (vm.TotalOperatingDays, vm.TotalFairCapacity, vm.TotalTicketsSold));
        Assert.Equal(33.3m, vm.OverallUtilizationPercent);
        Assert.Equal(95, vm.TotalTicketRevenue);
    }

    [Fact]
    public async Task LatestTicketComesFirst()
    {
        var vm = await _report.BuildAsync();

        Assert.Equal(new[] { "MELA-2", "MELA-1" }, vm.RecentTickets.Select(t => t.TicketCode));
        Assert.Equal("Karim", vm.RecentTickets[0].VisitorName);
    }

    [Fact]
    public async Task FairWithoutSales_HasNoRevenue()
    {
        var vm = await _report.BuildAsync(_books.FairId);

        Assert.Equal(0, vm.TotalTicketRevenue);
        Assert.Equal(0m, vm.OverallUtilizationPercent);
        Assert.Empty(vm.RecentTickets);
        Assert.Equal(20, vm.OperatingDays.Single().BaseTicketPrice);
    }

    [Fact]
    public async Task Search_FindsATicketByItsCode()
    {
        var vm = await _report.BuildAsync(search: "MELA-1");

        Assert.Equal("Nadia", vm.RecentTickets.Single().VisitorName);
    }

    [Fact]
    public async Task EmptyDatabase_DoesNotDivideByZero()
    {
        using var empty = TestDb.Create();

        var vm = await new AdminPassReport(empty, TestDb.FairRepository(empty)).BuildAsync();

        Assert.Equal(0m, vm.OverallUtilizationPercent);
    }
}
