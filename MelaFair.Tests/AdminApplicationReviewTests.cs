using MelaFair.Core.Enums;
using MelaFair.Web.Data;
using MelaFair.Web.Models.Entities;
using MelaFair.Web.Services;

namespace MelaFair.Tests;

public class AdminApplicationReviewTests
{
    private readonly ApplicationDbContext _db = TestDb.Create();
    private readonly AdminApplicationReview _review;
    private readonly JobPosting _job = new() { Fair = TestDb.Fair("Pohela Boishakh"), Title = "Cook", PositionsAvailable = 1 };

    public AdminApplicationReviewTests()
    {
        _review = new AdminApplicationReview(_db);
        _db.Add(_job);
    }

    private JobApplication Apply(string name, ApplicationStatus status = ApplicationStatus.Pending)
    {
        var application = new JobApplication { JobPosting = _job, Employee = TestDb.User(name), Status = status };
        _db.Add(application);
        _db.SaveChanges();
        return application;
    }

    [Fact]
    public async Task Accepting_FillsAPosition()
    {
        var nadia = Apply("Nadia");

        var (success, message) = await _review.ReviewAsync(nadia.JobApplicationId, ApplicationStatus.Accepted);

        Assert.True(success);
        Assert.Contains("'Cook'", message);
        Assert.Equal(ApplicationStatus.Accepted, nadia.Status);
        Assert.Equal(1, _job.PositionsFilled);
    }

    [Fact]
    public async Task Accepting_IsRefusedWhenEveryPositionIsFilled()
    {
        await _review.ReviewAsync(Apply("Nadia").JobApplicationId, ApplicationStatus.Accepted);
        var karim = Apply("Karim");

        var (success, message) = await _review.ReviewAsync(karim.JobApplicationId, ApplicationStatus.Accepted);

        Assert.False(success);
        Assert.Contains("already been filled", message);
        Assert.Equal(ApplicationStatus.Pending, karim.Status);
        Assert.Equal(1, _job.PositionsFilled);
    }

    [Fact]
    public async Task RejectingAnAcceptedPerson_FreesThePosition()
    {
        var nadia = Apply("Nadia");
        await _review.ReviewAsync(nadia.JobApplicationId, ApplicationStatus.Accepted);

        await _review.ReviewAsync(nadia.JobApplicationId, ApplicationStatus.Rejected);

        Assert.Equal(0, _job.PositionsFilled);
    }

    [Fact]
    public async Task RejectingAPendingPerson_LeavesThePositionsAlone()
    {
        await _review.ReviewAsync(Apply("Nadia").JobApplicationId, ApplicationStatus.Rejected);

        Assert.Equal(0, _job.PositionsFilled);
    }

    [Theory]
    [InlineData(ApplicationStatus.Pending)]
    [InlineData(ApplicationStatus.Shortlisted)]
    public async Task OnlyAcceptedAndRejectedAreAllowed(ApplicationStatus status)
    {
        Assert.False((await _review.ReviewAsync(Apply("Nadia").JobApplicationId, status)).success);
    }

    [Fact]
    public async Task UnknownApplication_IsReported()
    {
        Assert.Equal((false, "Job application not found."), await _review.ReviewAsync(999, ApplicationStatus.Accepted));
    }
}
