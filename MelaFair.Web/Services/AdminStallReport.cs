using Microsoft.EntityFrameworkCore;
using MelaFair.Core.Enums;
using MelaFair.Web.Data;
using MelaFair.Web.Models.ViewModels;
using MelaFair.Web.Repositories.Interfaces;

namespace MelaFair.Web.Services;

/// <summary>
/// Builds the admin overview of stalls: the filtered list and the totals of the chosen fair
/// </summary>
public class AdminStallReport
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IFairRepository _fairRepository;

    public AdminStallReport(ApplicationDbContext dbContext, IFairRepository fairRepository)
    {
        _dbContext = dbContext;
        _fairRepository = fairRepository;
    }

    public async Task<AdminStallsViewModel> BuildAsync(int? fairId = null, string? status = null, string? search = null)
    {
        var allFairs = (await _fairRepository.GetAllFairsAsync()).ToList();

        var query = _dbContext.Stalls
            .Include(s => s.Fair)
            .Include(s => s.Bookings.Where(b => b.PaymentStatus != PaymentStatus.Refunded))
                .ThenInclude(b => b.Vendor)
            .AsQueryable();

        if (fairId.HasValue && fairId.Value > 0)
        {
            query = query.Where(s => s.FairId == fairId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (status.Equals("booked", StringComparison.OrdinalIgnoreCase))
                query = query.Where(s => s.IsBooked);
            else if (status.Equals("available", StringComparison.OrdinalIgnoreCase))
                query = query.Where(s => !s.IsBooked);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s => s.StallNumber.Contains(search) || 
                                     (s.Fair != null && s.Fair.Title.Contains(search)) ||
                                     s.Bookings.Any(b => (b.Vendor != null && b.Vendor.FullName.Contains(search)) || 
                                                         (b.Vendor != null && b.Vendor.Email != null && b.Vendor.Email.Contains(search))));
        }

        var stallEntities = await query.OrderBy(s => s.Fair.Title).ThenBy(s => s.StallNumber).ToListAsync();

        var items = stallEntities.Select(s => {
            var activeBooking = s.Bookings.OrderByDescending(b => b.BookingDate).FirstOrDefault();
            return new AdminStallItemDto
            {
                StallId = s.StallId,
                FairId = s.FairId,
                FairTitle = s.Fair?.Title ?? "N/A",
                StallNumber = s.StallNumber,
                Category = s.Category,
                Size = s.Size,
                Price = s.Price,
                IsBooked = s.IsBooked,
                BookingId = activeBooking?.StallBookingId,
                VendorId = activeBooking?.VendorId,
                VendorName = activeBooking?.Vendor?.FullName ?? (s.IsBooked ? "Reserved Vendor" : null),
                VendorEmail = activeBooking?.Vendor?.Email,
                BookingDate = activeBooking?.BookingDate,
                AmountPaid = activeBooking?.AmountPaid,
                TransactionReference = activeBooking?.TransactionReference,
                PaymentStatus = activeBooking?.PaymentStatus,
                Notes = activeBooking?.Notes
            };
        }).ToList();

        var baseQuery = _dbContext.Stalls.AsQueryable();
        if (fairId.HasValue && fairId.Value > 0) baseQuery = baseQuery.Where(s => s.FairId == fairId.Value);

        var totalStalls = await baseQuery.CountAsync();
        var bookedStalls = await baseQuery.CountAsync(s => s.IsBooked);
        var totalRev = await _dbContext.StallBookings
            .Where(b => b.PaymentStatus == PaymentStatus.Paid && (!fairId.HasValue || b.FairId == fairId.Value))
            .SumAsync(b => (decimal?)b.AmountPaid) ?? 0m;

        var vm = new AdminStallsViewModel
        {
            SelectedFairId = fairId,
            SelectedStatus = status ?? "all",
            SearchQuery = search,
            Fairs = allFairs.Select(f => new FairOptionDto { FairId = f.FairId, Title = f.Title }).ToList(),
            TotalStalls = totalStalls,
            BookedStalls = bookedStalls,
            AvailableStalls = Math.Max(0, totalStalls - bookedStalls),
            OccupancyRate = totalStalls > 0 ? Math.Round(((decimal)bookedStalls / totalStalls) * 100m, 1) : 0m,
            TotalRevenue = totalRev,
            StallItems = items
        };

        return vm;
    }
}
