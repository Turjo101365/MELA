using MelaFair.Core.Enums;
using MelaFair.Web.Data;
using MelaFair.Web.Models.Entities;
using MelaFair.Web.Services;

namespace MelaFair.Tests;

public class AdminStaffReportTests
{
    private readonly ApplicationDbContext _db = TestDb.Create();
    private readonly AdminStaffReport _report;

    public AdminStaffReportTests()
    {
        _report = new AdminStaffReport(_db, TestDb.FairRepository(_db));

        var fair = TestDb.Fair("Pohela Boishakh");
        var guard = new JobPosting { Fair = fair, Vendor = TestDb.User("Karim"), Title = "Gate guard", Department = "Security", PositionsAvailable = 3, PositionsFilled = 1 };
        var cook = new JobPosting { Fair = fair, Title = "Cook", Department = "Food", PositionsAvailable = 2, IsActive = false };
        guard.Applications.Add(new JobApplication { Employee = TestDb.User("Nadia"), Status = ApplicationStatus.Accepted, ApplicationDate = DateTime.UtcNow.AddDays(-2) });
        guard.Applications.Add(new JobApplication { Employee = TestDb.User("Rahima"), ApplicationDate = DateTime.UtcNow });
        _db.AddRange(guard, cook);
        _db.SaveChanges();
    }

    [Fact]
    public async Task WithoutFilters_CountsJobsPositionsAndApplications()
    {
        var vm = await _report.BuildAsync();

        Assert.Equal((2, 1), (vm.TotalJobPostings, vm.ActiveJobs));
        Assert.Equal((5, 1), (vm.TotalPositionsAvailable, vm.TotalPositionsFilled));
        Assert.Equal((2, 1), (vm.TotalApplicationsReceived, vm.PendingApplications));
    }

    [Fact]
    public async Task NewestApplicationComesFirst()
    {
        var vm = await _report.BuildAsync();

        Assert.Equal(new[] { "Rahima", "Nadia" }, vm.Applications.Select(a => a.ApplicantName));
        Assert.Equal("Gate guard", vm.Applications[0].JobTitle);
    }

    [Fact]
    public async Task Department_FiltersJobsButStillOffersEveryDepartment()
    {
        var vm = await _report.BuildAsync(department: "Food");

        Assert.Equal("Cook", vm.JobPostings.Single().Title);
        Assert.Equal("Host Vendor", vm.JobPostings.Single().VendorName);
        Assert.Equal(new[] { "Food", "Security" }, vm.Departments.Order());
    }

    [Fact]
    public async Task Search_FindsAJobByItsVendor()
    {
        var vm = await _report.BuildAsync(search: "Karim");

        Assert.Equal("Gate guard", vm.JobPostings.Single().Title);
    }
}
