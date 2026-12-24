using Microsoft.EntityFrameworkCore;
using MelaFair.Core.Enums;
using MelaFair.Web.Data;
using MelaFair.Web.Models.ViewModels;
using MelaFair.Web.Repositories.Interfaces;

namespace MelaFair.Web.Services;

/// <summary>
/// Builds the admin overview of job postings and the applications for them
/// </summary>
public class AdminStaffReport
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IFairRepository _fairRepository;

    public AdminStaffReport(ApplicationDbContext dbContext, IFairRepository fairRepository)
    {
        _dbContext = dbContext;
        _fairRepository = fairRepository;
    }

    public async Task<AdminStaffJobsViewModel> BuildAsync(int? fairId = null, string? department = null, string? search = null)
    {
        var allFairs = (await _fairRepository.GetAllFairsAsync()).ToList();

        var query = _dbContext.JobPostings
            .Include(j => j.Fair)
            .Include(j => j.Vendor)
            .Include(j => j.Applications)
                .ThenInclude(a => a.Employee)
            .AsQueryable();

        if (fairId.HasValue && fairId.Value > 0)
        {
            query = query.Where(j => j.FairId == fairId.Value);
        }

        if (!string.IsNullOrWhiteSpace(department))
        {
            query = query.Where(j => j.Department == department);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(j => j.Title.Contains(search) || 
                                     j.Description.Contains(search) || 
                                     (j.Fair != null && j.Fair.Title.Contains(search)) || 
                                     (j.Vendor != null && j.Vendor.FullName.Contains(search)));
        }

        var postings = await query.OrderByDescending(j => j.CreatedAt).ToListAsync();

        var depts = await _dbContext.JobPostings.Select(j => j.Department).Distinct().ToListAsync();

        var postingDtos = postings.Select(j => new AdminJobPostingDto
        {
            JobPostingId = j.JobPostingId,
            FairId = j.FairId,
            FairTitle = j.Fair?.Title ?? "N/A",
            VendorId = j.VendorId ?? string.Empty,
            VendorName = j.Vendor?.FullName ?? "Host Vendor",
            VendorEmail = j.Vendor?.Email ?? string.Empty,
            Title = j.Title,
            Department = j.Department,
            Description = j.Description,
            Requirements = j.Requirements,
            DailyWage = j.DailyWage,
            PositionsAvailable = j.PositionsAvailable,
            PositionsFilled = j.PositionsFilled,
            ApplicationDeadline = j.ApplicationDeadline,
            IsActive = j.IsActive,
            ApplicationsCount = j.Applications.Count,
            PendingApplicationsCount = j.Applications.Count(a => a.Status == ApplicationStatus.Pending)
        }).ToList();

        var allApplications = postings.SelectMany(j => j.Applications).Select(a => new AdminJobApplicationDto
        {
            JobApplicationId = a.JobApplicationId,
            JobPostingId = a.JobPostingId,
            JobTitle = a.JobPosting?.Title ?? "N/A",
            FairTitle = a.JobPosting?.Fair?.Title ?? "N/A",
            Department = a.JobPosting?.Department ?? "General",
            ApplicantName = a.Employee?.FullName ?? "Applicant",
            ApplicantEmail = a.Employee?.Email ?? string.Empty,
            ContactPhone = a.ContactPhone,
            ResumeSummary = a.ResumeSummary,
            ExperienceYears = a.ExperienceYears,
            ApplicationDate = a.ApplicationDate,
            Status = a.Status
        }).OrderByDescending(a => a.ApplicationDate).ToList();

        var vm = new AdminStaffJobsViewModel
        {
            SelectedFairId = fairId,
            SelectedDepartment = department,
            SearchQuery = search,
            Fairs = allFairs.Select(f => new FairOptionDto { FairId = f.FairId, Title = f.Title }).ToList(),
            Departments = depts,
            TotalJobPostings = postingDtos.Count,
            ActiveJobs = postingDtos.Count(j => j.IsActive),
            TotalPositionsAvailable = postingDtos.Sum(j => j.PositionsAvailable),
            TotalPositionsFilled = postingDtos.Sum(j => j.PositionsFilled),
            TotalApplicationsReceived = allApplications.Count,
            PendingApplications = allApplications.Count(a => a.Status == ApplicationStatus.Pending),
            JobPostings = postingDtos,
            Applications = allApplications
        };

        return vm;
    }
}
