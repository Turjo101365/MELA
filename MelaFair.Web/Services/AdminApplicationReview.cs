using Microsoft.EntityFrameworkCore;
using MelaFair.Core.Enums;
using MelaFair.Web.Data;

namespace MelaFair.Web.Services;

/// <summary>
/// Lets an administrator accept or reject a job application and keeps the number of filled positions right
/// </summary>
public class AdminApplicationReview
{
    private readonly ApplicationDbContext _dbContext;

    public AdminApplicationReview(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(bool success, string message)> ReviewAsync(int applicationId, ApplicationStatus status)
    {
        var application = await _dbContext.JobApplications
            .Include(a => a.JobPosting)
            .FirstOrDefaultAsync(a => a.JobApplicationId == applicationId);

        if (application == null)
        {
            return (false, "Job application not found.");
        }

        if (status != ApplicationStatus.Accepted && status != ApplicationStatus.Rejected)
        {
            return (false, "Please select a valid status (Accepted or Rejected).");
        }

        if (status == ApplicationStatus.Accepted && application.JobPosting.PositionsFilled >= application.JobPosting.PositionsAvailable)
        {
            return (false, "All positions have already been filled for this job role.");
        }

        var previousStatus = application.Status;
        application.Status = status;

        if (status == ApplicationStatus.Accepted && previousStatus != ApplicationStatus.Accepted)
        {
            application.JobPosting.PositionsFilled++;
        }
        else if (status == ApplicationStatus.Rejected && previousStatus == ApplicationStatus.Accepted)
        {
            application.JobPosting.PositionsFilled = Math.Max(0, application.JobPosting.PositionsFilled - 1);
        }

        await _dbContext.SaveChangesAsync();
        return (true, $"Application #{applicationId} for '{application.JobPosting.Title}' has been marked as {status}.");
    }
}
