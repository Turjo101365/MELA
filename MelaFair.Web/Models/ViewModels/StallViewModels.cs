using System.ComponentModel.DataAnnotations;
using MelaFair.Core.Enums;

namespace MelaFair.Web.Models.ViewModels;

/// <summary>
/// View model for Vendor stall booking checkout
/// </summary>
public class StallBookingViewModel
{
    public int FairId { get; set; }
    public string FairTitle { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal BaseStallPrice { get; set; }

    [Required(ErrorMessage = "Please select at least one stall to book")]
    public List<int> SelectedStallIds { get; set; } = new();

    public string? Notes { get; set; }

    // Display listings
    public List<StallItemDto> AvailableStalls { get; set; } = new();
    public List<StallItemDto> AllStalls { get; set; } = new();
}

public class StallItemDto
{
    public int StallId { get; set; }
    public string StallNumber { get; set; } = string.Empty;
    public StallCategory Category { get; set; }
    public StallSize Size { get; set; }
    public decimal Price { get; set; }
    public bool IsBooked { get; set; }
    public string? BookedBy { get; set; }
}

/// <summary>
/// View model for Vendor's booked stalls list
/// </summary>
public class MyStallsViewModel
{
    public List<StallBookingItemDto> Bookings { get; set; } = new();
    public int TotalBookings => Bookings.Count;
    public decimal TotalInvested => Bookings.Where(b => b.PaymentStatus == PaymentStatus.Paid).Sum(b => b.AmountPaid);
    public int ActiveStallsCount => Bookings.Count(b => b.EndDate >= DateTime.Today && b.PaymentStatus == PaymentStatus.Paid);
}

public class StallBookingItemDto
{
    public int BookingId { get; set; }
    public int StallId { get; set; }
    public string StallNumber { get; set; } = string.Empty;
    public string FairTitle { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public StallCategory Category { get; set; }
    public StallSize Size { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime BookingDate { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public bool IsUpcoming => StartDate > DateTime.Today;
    public bool IsOngoing => StartDate <= DateTime.Today && EndDate >= DateTime.Today;
    public bool IsPast => EndDate < DateTime.Today;
}

/// <summary>
/// View model for Official Stall Lease Permit & Tax Invoice
/// </summary>
public class StallReceiptViewModel
{
    public int BookingId { get; set; }
    public int StallId { get; set; }
    public string TransactionReference { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public string VendorEmail { get; set; } = string.Empty;
    public string FairTitle { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string StallNumber { get; set; } = string.Empty;
    public StallCategory Category { get; set; }
    public StallSize Size { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime BookingDate { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public string? Notes { get; set; }
    public decimal BasePrice { get; set; }
    public decimal EstimatedDailyFootfall { get; set; }
}
