using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FocusFlowAI.Models;
using FocusFlowAI.ViewModels;

namespace FocusFlowAI.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new MeetingNotesViewModel());
    }


[HttpPost]
     [ValidateAntiForgeryToken]
     public IActionResult Analyze(MeetingNotesViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }
ViewBag.Message = " your meeting notes were received successfully!";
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
