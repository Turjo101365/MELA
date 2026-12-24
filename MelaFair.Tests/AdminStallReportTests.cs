using MelaFair.Core.Enums;
using MelaFair.Web.Data;
using MelaFair.Web.Services;

namespace MelaFair.Tests;

public class AdminStallReportTests
{
    private readonly ApplicationDbContext _db = TestDb.Create();
    private readonly AdminStallReport _report;
    private readonly int _pohelaId;

    public AdminStallReportTests()
    {
        _report = new AdminStallReport(_db, TestDb.FairRepository(_db));

        var pohela = TestDb.Fair("Pohela Boishakh");
        var books = TestDb.Fair("Book Fair");
        var karim = TestDb.User("Karim");
        var a1 = TestDb.Stall(pohela, "A-1", booked: true);
        var a2 = TestDb.Stall(pohela, "A-2");
        var b1 = TestDb.Stall(books, "B-1", booked: true);
        _db.AddRange(a1, a2, b1);
        _db.AddRange(
            TestDb.Booking(a1, karim, 1000),
            TestDb.Booking(a2, karim, 700, PaymentStatus.Refunded),
            TestDb.Booking(b1, TestDb.User("Rahima"), 2500));
        _db.SaveChanges();
        _pohelaId = pohela.FairId;
    }

    [Fact]
    public async Task WithoutFilters_ShowsEveryStallAndTheTotals()
    {
        var vm = await _report.BuildAsync();

        Assert.Equal(new[] { "B-1", "A-1", "A-2" }, vm.StallItems.Select(s => s.StallNumber));
        Assert.Equal((3, 2, 1), (vm.TotalStalls, vm.BookedStalls, vm.AvailableStalls));
        Assert.Equal(66.7m, vm.OccupancyRate);
        Assert.Equal(3500, vm.TotalRevenue);
        Assert.Equal("all", vm.SelectedStatus);
    }

    [Fact]
    public async Task ForOneFair_CountsOnlyThatFair()
    {
        var vm = await _report.BuildAsync(_pohelaId);

        Assert.Equal(2, vm.TotalStalls);
        Assert.Equal(50m, vm.OccupancyRate);
        Assert.Equal(1000, vm.TotalRevenue);
        Assert.Equal(2, vm.Fairs.Count);
    }

    [Theory]
    [InlineData("booked", new[] { "B-1", "A-1" })]
    [InlineData("AVAILABLE", new[] { "A-2" })]
    public async Task Status_FiltersTheListButNotTheTotals(string status, string[] expected)
    {
        var vm = await _report.BuildAsync(status: status);

        Assert.Equal(expected, vm.StallItems.Select(s => s.StallNumber));
        Assert.Equal(3, vm.TotalStalls);
    }

    [Theory]
    [InlineData("A-2")]
    [InlineData("Karim")]
    [InlineData("karim@example.com")]
    public async Task Search_LooksAtStallAndVendor(string search)
    {
        var vm = await _report.BuildAsync(search: search);

        Assert.Contains(vm.StallItems, s => s.StallNumber == "A-2");
        Assert.DoesNotContain(vm.StallItems, s => s.StallNumber == "B-1");
    }

    [Fact]
    public async Task RefundedBooking_IsNotShownAsTheVendorOfAStall()
    {
        _db.ChangeTracker.Clear();

        var stall = (await _report.BuildAsync(search: "A-2")).StallItems.Single();

        Assert.False(stall.IsBooked);
        Assert.Null(stall.VendorName);
        Assert.Null(stall.AmountPaid);
    }
}
