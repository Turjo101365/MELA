using System.ComponentModel.DataAnnotations;
using MelaFair.Core.Enums;

namespace MelaFair.Web.Models.ViewModels;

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
