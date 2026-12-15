using DesulfurizationOptimizer.Data;
using DesulfurizationOptimizer.Models;
using DesulfurizationOptimizer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DesulfurizationOptimizer.Controllers;

public class HomeController(ApplicationDbContext db, ILogger<HomeController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.History = await GetHistory();
        ViewBag.DatabaseAvailable = await IsDatabaseAvailable();
        return View(new CalculationInput());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(CalculationInput input)
    {
        if (input.TargetSulfurPercent >= input.InitialSulfurPercent)
            ModelState.AddModelError(nameof(input.TargetSulfurPercent), "Целевое содержание должно быть меньше начального.");

        if (!ModelState.IsValid)
        {
            ViewBag.History = await GetHistory();
            ViewBag.DatabaseAvailable = await IsDatabaseAvailable();
            return View("Index", input);
        }

        var result = DesulfurizationCalculator.Calculate(input);
        try
        {
            db.CalculationRecords.Add(new CalculationRecord
            {
                IronMassTonnes = input.IronMassTonnes,
                InitialSulfurPercent = input.InitialSulfurPercent,
                TargetSulfurPercent = input.TargetSulfurPercent,
                TemperatureCelsius = input.TemperatureCelsius,
                SulfurRemovedKg = result.SulfurRemovedKg,
                ReagentRequiredKg = result.ReagentRequiredKg,
                RemovalEfficiencyPercent = result.RemovalEfficiencyPercent
            });
            await db.SaveChangesAsync();
            result.SavedToDatabase = true;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not save calculation to PostgreSQL.");
            result.SavedToDatabase = false;
        }

        ViewBag.Result = result;
        ViewBag.History = await GetHistory();
        ViewBag.DatabaseAvailable = await IsDatabaseAvailable();
        return View("Index", input);
    }

    private async Task<List<CalculationRecord>> GetHistory()
    {
        try { return await db.CalculationRecords.OrderByDescending(x => x.CreatedAtUtc).Take(8).ToListAsync(); }
        catch { return new List<CalculationRecord>(); }
    }

    private async Task<bool> IsDatabaseAvailable()
    {
        try { return await db.Database.CanConnectAsync(); }
        catch { return false; }
    }
}
