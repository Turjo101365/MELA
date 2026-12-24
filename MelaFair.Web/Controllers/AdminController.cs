using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MelaFair.Core.Constants;
using MelaFair.Core.Enums;
using MelaFair.Web.Models.ViewModels;
using MelaFair.Web.Services;

namespace MelaFair.Web.Controllers;

/// <summary>
/// Controller for Fair Administrators to provision fairs, inspect analytics views, and manage events
/// </summary>
[Authorize(Roles = RoleConstants.Admin)]
public class AdminController : Controller
{
    private readonly FairService _fairService;
    private readonly StallBookingService _stallBookingService;
    private readonly RecruitmentService _recruitmentService;
    private readonly AdminStallReport _stallReport;
    private readonly AdminPassReport _passReport;
    private readonly AdminStaffReport _staffReport;
    private readonly AdminApplicationReview _applicationReview;

    public AdminController(
        FairService fairService,
        StallBookingService stallBookingService,
        RecruitmentService recruitmentService,
        AdminStallReport adminStallReport,
        AdminPassReport adminPassReport,
        AdminStaffReport adminStaffReport,
        AdminApplicationReview adminApplicationReview)
    {
        _fairService = fairService;
        _stallBookingService = stallBookingService;
        _recruitmentService = recruitmentService;
        _stallReport = adminStallReport;
        _passReport = adminPassReport;
        _staffReport = adminStaffReport;
        _applicationReview = adminApplicationReview;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var dashboardData = await _fairService.GetAdminDashboardDataAsync();
        return View(dashboardData);
    }

    [HttpGet]
    public IActionResult CreateFair()
    {
        return View(new CreateFairViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFair(CreateFairViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, fairId, message) = await _fairService.CreateFairAsync(model);
        if (success)
        {
            TempData["SuccessMessage"] = $"{message} (Fair #{fairId}: {model.Title})";
            return RedirectToAction("ManageFairs");
        }

        ModelState.AddModelError(string.Empty, message);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ManageFairs()
    {
        var fairs = await _fairService.GetAllFairsAsync();
        return View(fairs);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFair(int id)
    {
        bool deleted = await _fairService.DeleteFairAsync(id);
        if (deleted)
        {
            TempData["SuccessMessage"] = "Fair and its associated operating days, stalls, and tickets were successfully deleted.";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to delete fair. Fair not found.";
        }

        return RedirectToAction("ManageFairs");
    }

    [HttpGet]
    public async Task<IActionResult> Analytics(int? fairId = null)
    {
        var summaries = await _fairService.GetFairSummariesAsync();
        var dailyCounts = await _fairService.GetDailyVisitorCountsAsync(fairId);

        ViewBag.SelectedFairId = fairId;
        ViewBag.FairSummaries = summaries;
        ViewBag.AllFairs = await _fairService.GetAllFairsAsync();

        return View(dailyCounts);
    }

    [HttpGet]
    public async Task<IActionResult> Stalls(int? fairId = null, string? status = null, string? search = null)
    {
        return View(await _stallReport.BuildAsync(fairId, status, search));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelStallBooking(int bookingId, int? fairId = null)
    {
        var (success, message) = await _stallBookingService.CancelBookingAsync(bookingId, string.Empty, isAdmin: true);
        if (success)
        {
            TempData["SuccessMessage"] = message;
        }
        else
        {
            TempData["ErrorMessage"] = message;
        }

        return RedirectToAction(nameof(Stalls), new { fairId });
    }

    [HttpGet]
    public async Task<IActionResult> Passes(int? fairId = null, string? search = null)
    {
        return View(await _passReport.BuildAsync(fairId, search));
    }

    [HttpGet]
    public async Task<IActionResult> StaffJobs(int? fairId = null, string? department = null, string? search = null)
    {
        return View(await _staffReport.BuildAsync(fairId, department, search));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewJobApplication(int applicationId, ApplicationStatus status, int? fairId = null)
    {
        var (success, message) = await _applicationReview.ReviewAsync(applicationId, status);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = message;
        return RedirectToAction(nameof(StaffJobs), new { fairId });
    }
}
