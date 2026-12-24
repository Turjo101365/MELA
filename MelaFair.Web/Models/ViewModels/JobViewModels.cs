using System.ComponentModel.DataAnnotations;
using MelaFair.Core.Enums;

namespace MelaFair.Web.Models.ViewModels;

/// <summary>
/// View model for Employee job applications
/// </summary>
public class ApplyJobViewModel
{
    public int JobPostingId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string FairTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal DailyWage { get; set; }
    public string Requirements { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please summarize your skills and experience")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Resume summary must be at least 10 characters")]
    public string ResumeSummary { get; set; } = string.Empty;

    [Range(0, 40, ErrorMessage = "Experience must be between 0 and 40 years")]
    public int ExperienceYears { get; set; } = 0;

    [Required(ErrorMessage = "Contact phone number is required")]
    [Phone(ErrorMessage = "Please enter a valid phone number")]
    public string ContactPhone { get; set; } = string.Empty;
}

/// <summary>
/// View model for Employee's submitted applications
/// </summary>
public class MyApplicationsViewModel
{
    public List<JobApplicationItemDto> Applications { get; set; } = new();
}

public class JobApplicationItemDto
{
    public int ApplicationId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string FairTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public decimal DailyWage { get; set; }
    public DateTime ApplicationDate { get; set; }
    public ApplicationStatus Status { get; set; }
    public string ResumeSummary { get; set; } = string.Empty;
}

/// <summary>Vendor-owned temporary staff job posting editor.</summary>
public class VendorJobPostingViewModel
{
    public int JobPostingId { get; set; }

    [Required(ErrorMessage = "Select one of your leased fair locations")]
    public int FairId { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string Department { get; set; } = "Stall Operations";
    [Required]
    public string Description { get; set; } = string.Empty;
    [Required]
    public string Requirements { get; set; } = string.Empty;
    [Range(1, 1000000)]
    public decimal DailyWage { get; set; }
    [Range(1, 100)]
    public int PositionsAvailable { get; set; } = 1;
    [DataType(DataType.Date), Display(Name = "Application deadline")]
    public DateTime ApplicationDeadline { get; set; } = DateTime.Today.AddDays(7);
    public bool IsActive { get; set; } = true;
    public List<FairOptionDto> AvailableFairs { get; set; } = new();
}

public class VendorJobPostingItemDto
{
    public int JobPostingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FairTitle { get; set; } = string.Empty;
    public int PositionsAvailable { get; set; }
    public int PositionsFilled { get; set; }
    public int ApplicationCount { get; set; }
    public bool IsActive { get; set; }
    public DateTime ApplicationDeadline { get; set; }
}

public class VendorJobApplicationsViewModel
{
    public int JobPostingId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public List<VendorApplicationItemDto> Applications { get; set; } = new();
}

public class VendorApplicationItemDto
{
    public int ApplicationId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ResumeSummary { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public DateTime ApplicationDate { get; set; }
    public ApplicationStatus Status { get; set; }
}
