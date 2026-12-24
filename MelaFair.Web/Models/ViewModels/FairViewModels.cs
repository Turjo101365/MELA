using System.ComponentModel.DataAnnotations;

namespace MelaFair.Web.Models.ViewModels;

/// <summary>
/// View model for creating a new cultural fair with stalls and operating schedule
/// </summary>
public class CreateFairViewModel
{
    [Required(ErrorMessage = "Fair title is required")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required")]
    [StringLength(200)]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Start date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(7);

    [Required(ErrorMessage = "End date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(14);

    [Required(ErrorMessage = "Daily capacity is required")]
    [Range(10, 100000, ErrorMessage = "Daily capacity must be between 10 and 100,000")]
    [Display(Name = "Daily Visitor Capacity")]
    public int DailyCapacity { get; set; } = 5000;

    [Required(ErrorMessage = "Stall count is required")]
    [Range(1, 1000, ErrorMessage = "Stall count must be between 1 and 1,000")]
    [Display(Name = "Total Stalls to Generate")]
    public int TotalStalls { get; set; } = 50;

    [Required(ErrorMessage = "Base stall price is required")]
    [Range(1, 1000000, ErrorMessage = "Base stall lease price must be greater than 0")]
    [Display(Name = "Base Stall Lease Price (BDT/USD)")]
    public decimal BaseStallPrice { get; set; } = 1500;

    [Required(ErrorMessage = "Base ticket price is required")]
    [Range(0, 10000, ErrorMessage = "Ticket price must be positive")]
    [Display(Name = "Admission Ticket Price")]
    public decimal BaseTicketPrice { get; set; } = 50;

    [Display(Name = "Banner Image URL")]
    public string? BannerImageUrl { get; set; }
}

public class FairOptionDto
{
    public int FairId { get; set; }
    public string Title { get; set; } = string.Empty;
}

/// <summary>
/// Mapped to SQL View: vw_FairSummary
/// </summary>
public class FairSummaryViewModel
{
    public int FairId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }
    public int TotalStalls { get; set; }
    public int BookedStalls { get; set; }
    public int AvailableStalls { get; set; }
    public decimal StallOccupancyRate { get; set; }
    public int TotalOperatingDays { get; set; }
    public int TotalTicketCapacity { get; set; }
    public int TotalTicketsSold { get; set; }
    public decimal TicketCapacitySoldPercentage { get; set; }
    public decimal StallRevenue { get; set; }
    public decimal TicketRevenue { get; set; }
    public decimal TotalRevenue { get; set; }
    public int ActiveJobPostings { get; set; }
}

/// <summary>
/// Mapped to SQL View: vw_DailyVisitorCount
/// </summary>
public class DailyVisitorCountViewModel
{
    public int FairId { get; set; }
    public string FairTitle { get; set; } = string.Empty;
    public DateTime FairDate { get; set; }
    public int DailyCapacity { get; set; }
    public int TicketsSold { get; set; }
    public int RemainingCapacity { get; set; }
    public decimal CapacityUtilizationPercent { get; set; }
    public decimal DailyTicketRevenue { get; set; }
}
