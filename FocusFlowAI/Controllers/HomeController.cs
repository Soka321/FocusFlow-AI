using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FocusFlowAI.Models;
using FocusFlowAI.Services;
using FocusFlowAI.ViewModels;
using FocusFlowAI.Data;
using Microsoft.EntityFrameworkCore;

namespace FocusFlowAI.Controllers;

public class HomeController : Controller
{
    private readonly IAIService _aiService;
    private readonly AppDbContext _context;

    //initializing
    public HomeController(IAIService aiService, AppDbContext context)
    {
        _aiService = aiService;
        _context = context;
    }

//displaying saved action items in the dashboard
    [HttpGet]
    public  async Task<IActionResult> Index()
    {
        var actionItems = await _context.ActionItems.AsNoTracking().ToListAsync();
        ViewBag.ActionItems = actionItems;
        ViewBag.SavedActionItems = actionItems;

        ViewBag.TotalTasks = actionItems.Count;  // counts all saved tasks
        ViewBag.CompletedTasks = actionItems.Count(x => x.IsCompleted); //counts completed tasks
        ViewBag.PendingTasks = actionItems.Count(x => !x.IsCompleted); //counts tasks that are not completed

    
        return View(new MeetingNotesViewModel());
    }

//Uses AIService for it to work
[HttpPost]
     [ValidateAntiForgeryToken]
     public async Task<IActionResult> Analyze(MeetingNotesViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        try
        {
            var result = await _aiService.AnalyzeNotesAsync(model.Notes);
// saving all the action items from Gemini into the database
            if(result.ActionItems.Any())
            {
                _context.ActionItems.AddRange(result.ActionItems);

                await _context.SaveChangesAsync();
            }

            
            ViewBag.Summary = result.Summary;
            ViewBag.ActionItems = result.ActionItems;
        }catch (Exception)
        {
            ModelState.AddModelError(
                string.Empty,
                "Something went wrong while analysing your notes. Please try again.");

            return View("Index", model);
        }

        return View("Index", model);
    }
    
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
