using CampusManagementSystem.Data;
using CampusManagementSystem.Models;
using CampusManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CampusManagementSystem.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken) => View(new DashboardViewModel
    {
        TotalStudents = await context.Students.CountAsync(cancellationToken),
        SpecialtyCount = await context.Students.Select(s => s.Specialty).Distinct().CountAsync(cancellationToken),
        WithAvatarCount = await context.Students.CountAsync(s => s.ProfileImagePath != null, cancellationToken)
    });

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatusCode(int code)
    {
        Response.StatusCode = code;
        ViewData["StatusCode"] = code;
        return View("StatusCode");
    }
}
