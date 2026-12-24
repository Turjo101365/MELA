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
