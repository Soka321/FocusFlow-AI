using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FocusFlowAI.Models;
using FocusFlowAI.Services;
using FocusFlowAI.ViewModels;

namespace FocusFlowAI.Controllers;

public class HomeController : Controller
{
    private readonly IAIService _aiService;
    public HomeController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpGet]
    public IActionResult Index()
    {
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
