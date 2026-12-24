using Microsoft.EntityFrameworkCore;
using MelaFair.Core.Enums;
using MelaFair.Web.Data;
using MelaFair.Web.Models.ViewModels;
using MelaFair.Web.Repositories.Interfaces;

namespace MelaFair.Web.Services;

/// <summary>
/// Builds the admin overview of passes: capacity per day, latest tickets and revenue
/// </summary>
public class AdminPassReport
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IFairRepository _fairRepository;

    public AdminPassReport(ApplicationDbContext dbContext, IFairRepository fairRepository)
    {
        _dbContext = dbContext;
        _fairRepository = fairRepository;
    }

    public async Task<AdminPassesViewModel> BuildAsync(int? fairId = null, string? search = null)
    {
        var allFairs = (await _fairRepository.GetAllFairsAsync()).ToList();

        var daysQuery = _dbContext.FairDays
            .Include(fd => fd.Fair)
            .AsQueryable();

        if (fairId.HasValue && fairId.Value > 0)
        {
            daysQuery = daysQuery.Where(fd => fd.FairId == fairId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            daysQuery = daysQuery.Where(fd => fd.Fair.Title.Contains(search));
        }

        var days = await daysQuery.OrderBy(fd => fd.Date).ToListAsync();

        var operatingDaysDtos = days.Select(d => new AdminPassFairDayDto
        {
            FairDayId = d.FairDayId,
            FairId = d.FairId,
            FairTitle = d.Fair?.Title ?? "N/A",
            Date = d.Date,
            DailyCapacity = d.DailyCapacity,
            TicketsSold = d.TicketsSold,
            BaseTicketPrice = d.Fair?.BaseTicketPrice ?? 0m
        }).ToList();

        var ticketsQuery = _dbContext.Tickets
            .Include(t => t.Fair)
            .Include(t => t.FairDay)
            .Include(t => t.Visitor)
            .AsQueryable();

        if (fairId.HasValue && fairId.Value > 0)
        {
            ticketsQuery = ticketsQuery.Where(t => t.FairId == fairId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            ticketsQuery = ticketsQuery.Where(t => t.TicketCode.Contains(search) || 
                                                  (t.Visitor != null && t.Visitor.FullName.Contains(search)) || 
                                                  (t.Visitor != null && t.Visitor.Email != null && t.Visitor.Email.Contains(search)) ||
                                                  (t.Fair != null && t.Fair.Title.Contains(search)));
        }

        var ticketsList = await ticketsQuery
            .OrderByDescending(t => t.PurchaseDate)
            .Take(50)
            .ToListAsync();

        var recentTickets = ticketsList.Select(t => new AdminTicketItemDto
        {
            TicketId = t.TicketId,
            TicketCode = t.TicketCode,
            FairId = t.FairId,
            FairTitle = t.Fair?.Title ?? "N/A",
            VisitDate = t.FairDay?.Date ?? DateTime.MinValue,
            VisitorId = t.VisitorId,
            VisitorName = t.Visitor?.FullName ?? "Attendee",
            VisitorEmail = t.Visitor?.Email ?? string.Empty,
            PricePaid = t.PricePaid,
            PurchaseDate = t.PurchaseDate
        }).ToList();

        int totalCap = operatingDaysDtos.Sum(d => d.DailyCapacity);
        int totalSold = operatingDaysDtos.Sum(d => d.TicketsSold);
        decimal totalRev = await _dbContext.Tickets
            .Where(t => !fairId.HasValue || t.FairId == fairId.Value)
            .SumAsync(t => (decimal?)t.PricePaid) ?? 0m;

        var vm = new AdminPassesViewModel
        {
            SelectedFairId = fairId,
            SearchQuery = search,
            Fairs = allFairs.Select(f => new FairOptionDto { FairId = f.FairId, Title = f.Title }).ToList(),
            TotalTicketsSold = totalSold,
            TotalTicketRevenue = totalRev,
            TotalFairCapacity = totalCap,
            OverallUtilizationPercent = totalCap > 0 ? Math.Round(((decimal)totalSold / totalCap) * 100m, 1) : 0m,
            TotalOperatingDays = operatingDaysDtos.Count,
            OperatingDays = operatingDaysDtos,
            RecentTickets = recentTickets
        };

        return vm;
    }
}
