using System.ComponentModel.DataAnnotations;
using MelaFair.Core.Enums;
using MelaFair.Web.Models.Entities;

namespace MelaFair.Web.Models.ViewModels;

/// <summary>
/// Comprehensive dashboard view model for commercial fair vendors
/// </summary>
public class VendorDashboardViewModel
{
    public string VendorName { get; set; } = string.Empty;
    public string VendorEmail { get; set; } = string.Empty;
    public int TotalStallsLeased { get; set; }
    public int ActiveFairsCount { get; set; }
    public decimal TotalAmountInvested { get; set; }
    public int UpcomingFairsCount { get; set; }
    public decimal AverageStallRate => TotalStallsLeased > 0 ? TotalAmountInvested / TotalStallsLeased : 0;

    // Next nearest upcoming event
    public StallBookingItemDto? NextUpcomingBooking { get; set; }
    public int DaysUntilNextFair { get; set; }

    // Lists
    public List<StallBookingItemDto> RecentBookings { get; set; } = new();
    public List<Fair> RecommendedFairs { get; set; } = new();

    // Chart.js analytics dictionaries
    public Dictionary<string, int> CategoryDistribution { get; set; } = new();
    public Dictionary<string, decimal> SpendingByFair { get; set; } = new();
}

/// <summary>
/// View model for Visitor ticket purchase
/// </summary>
public class TicketPurchaseViewModel
{
    public int FairId { get; set; }
    public string FairTitle { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public decimal BaseTicketPrice { get; set; }

    [Required(ErrorMessage = "Please select a visit date")]
    public int FairDayId { get; set; }

    [Required(ErrorMessage = "Please specify number of tickets")]
    [Range(1, 50, ErrorMessage = "Group ticket bookings can be between 1 and 50 tickets")]
    public int Quantity { get; set; } = 1;

    [Required(ErrorMessage = "Please select a payment mode")]
    public string PaymentMethod { get; set; } = "bKash";

    public decimal TotalAmount { get; set; }

    public List<FairDayOptionDto> AvailableDays { get; set; } = new();
}

public class FairDayOptionDto
{
    public int FairDayId { get; set; }
    public DateTime Date { get; set; }
    public int DailyCapacity { get; set; }
    public int TicketsSold { get; set; }
    public int RemainingCapacity => Math.Max(0, DailyCapacity - TicketsSold);
    public bool IsSoldOut => RemainingCapacity <= 0;
}

/// <summary>
/// View model for Visitor's tickets list
/// </summary>
public class MyTicketsViewModel
{
    public List<VisitorTicketItemDto> Tickets { get; set; } = new();
}

public class VisitorTicketItemDto
{
    public int TicketId { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public string FairTitle { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal PricePaid { get; set; }
    public int Quantity { get; set; }
    public TicketStatus Status { get; set; }
    public bool IsUpcoming => VisitDate.Date >= DateTime.Today && Status == TicketStatus.Valid;
    public bool IsPast => VisitDate.Date < DateTime.Today;
}

/// <summary>
/// Comprehensive dashboard view model for cultural fair visitors / attendees
/// </summary>
public class VisitorDashboardViewModel
{
    public string VisitorName { get; set; } = string.Empty;
    public string VisitorEmail { get; set; } = string.Empty;

    // KPI Metrics
    public int TotalPassesPurchased { get; set; }
    public int TotalBookingsCount { get; set; }
    public int ActiveUpcomingPassesCount { get; set; }
    public decimal TotalAmountSpent { get; set; }
    public int FairsVisitedCount { get; set; }
    public decimal AveragePassCost => TotalPassesPurchased > 0 ? TotalAmountSpent / TotalPassesPurchased : 0;

    // Nearest upcoming festival visit
    public VisitorTicketItemDto? NextUpcomingPass { get; set; }
    public int DaysUntilNextVisit { get; set; }

    // Lists & Collections
    public List<VisitorTicketItemDto> RecentTickets { get; set; } = new();
    public List<VisitorTicketItemDto> UpcomingPasses { get; set; } = new();
    public List<Fair> RecommendedFairs { get; set; } = new();
}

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

/// <summary>
/// Admin aggregated dashboard view model
/// </summary>
public class AdminDashboardViewModel
{
    public int TotalFairs { get; set; }
    public int ActiveFairs { get; set; }
    public int TotalStalls { get; set; }
    public int TotalStallsBooked { get; set; }
    public int TotalTicketsSold { get; set; }
    public decimal TotalStallRevenue { get; set; }
    public decimal TotalTicketRevenue { get; set; }
    public decimal TotalRevenue => TotalStallRevenue + TotalTicketRevenue;
    public int TotalJobApplications { get; set; }

    public List<FairSummaryViewModel> FairSummaries { get; set; } = new();
    public List<DailyVisitorCountViewModel> DailyVisitorAnalytics { get; set; } = new();
}
