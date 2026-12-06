using CampusManagementSystem.Data;
using CampusManagementSystem.Models;
using CampusManagementSystem.Services.Interfaces;
using CampusManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusManagementSystem.Controllers;

[Authorize]
public class StudentsController(ApplicationDbContext context, IProfileImageService imageService, ILogger<StudentsController> logger) : Controller
{
    private const int PageSize = 5;

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1, CancellationToken cancellationToken = default)
    {
        var query = context.Students.AsNoTracking();
        searchString = string.IsNullOrWhiteSpace(searchString) ? null : searchString.Trim();
        if (searchString is not null) query = query.Where(s => s.FirstName.Contains(searchString) || s.LastName.Contains(searchString) || s.Specialty.Contains(searchString));
        pageNumber = Math.Max(pageNumber, 1);
        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        pageNumber = Math.Min(pageNumber, Math.Max(totalPages, 1));
        var students = await query.OrderBy(s => s.Id).Skip((pageNumber - 1) * PageSize).Take(PageSize).ToListAsync(cancellationToken);
        return View(new StudentIndexViewModel { Students = students, SearchString = searchString, CurrentPage = pageNumber, PageSize = PageSize, TotalCount = totalCount, TotalPages = totalPages });
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        return student is null ? NotFound() : View(student);
    }

    [Authorize(Roles = "Admin")] public IActionResult Create() => View(new CreateStudentViewModel());

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken, RequestSizeLimit(3_000_000)]
    public async Task<IActionResult> Create(CreateStudentViewModel model, CancellationToken cancellationToken)
    {
        string? newImagePath = null;
        if (model.ProfileImage is not null)
        {
            var upload = await imageService.SaveAsync(model.ProfileImage, cancellationToken);
            if (!upload.Succeeded) ModelState.AddModelError(nameof(model.ProfileImage), upload.Error!); else newImagePath = upload.RelativePath;
        }
        if (!ModelState.IsValid) { if (newImagePath is not null) await imageService.DeleteAsync(newImagePath, cancellationToken); return View(model); }
        context.Students.Add(new Student { FirstName = model.FirstName, LastName = model.LastName, Specialty = model.Specialty, Email = model.Email, Course = model.Course, ProfileImagePath = newImagePath });
        try { await context.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException exception) { await imageService.DeleteAsync(newImagePath, cancellationToken); logger.LogError(exception, "Студентті сақтау сәтсіз аяқталды."); ModelState.AddModelError(string.Empty, "Студентті сақтау кезінде қате пайда болды."); return View(model); }
        TempData["Success"] = "Студент сәтті қосылды."; return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var student = await context.Students.FindAsync([id], cancellationToken);
        return student is null ? NotFound() : View(new EditStudentViewModel { Id = student.Id, FirstName = student.FirstName, LastName = student.LastName, Specialty = student.Specialty, Email = student.Email, Course = student.Course, ExistingImagePath = student.ProfileImagePath });
    }

    [HttpPost, Authorize(Roles = "Admin"), ValidateAntiForgeryToken, RequestSizeLimit(3_000_000)]
    public async Task<IActionResult> Edit(int id, EditStudentViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        var student = await context.Students.FindAsync([id], cancellationToken); if (student is null) return NotFound();
        string? newImagePath = null;
        if (model.ProfileImage is not null) { var upload = await imageService.SaveAsync(model.ProfileImage, cancellationToken); if (!upload.Succeeded) ModelState.AddModelError(nameof(model.ProfileImage), upload.Error!); else newImagePath = upload.RelativePath; }
        if (!ModelState.IsValid) { await imageService.DeleteAsync(newImagePath, cancellationToken); model.ExistingImagePath = student.ProfileImagePath; return View(model); }
        var oldImagePath = student.ProfileImagePath;
        student.FirstName = model.FirstName; student.LastName = model.LastName; student.Specialty = model.Specialty; student.Email = model.Email; student.Course = model.Course;
        if (newImagePath is not null) student.ProfileImagePath = newImagePath;
        try { await context.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException exception) { await imageService.DeleteAsync(newImagePath, cancellationToken); logger.LogError(exception, "Студентті жаңарту сәтсіз аяқталды."); ModelState.AddModelError(string.Empty, "Студентті сақтау кезінде қате пайда болды."); model.ExistingImagePath = oldImagePath; return View(model); }
        if (newImagePath is not null) await imageService.DeleteAsync(oldImagePath, cancellationToken);
        TempData["Success"] = "Студент деректері жаңартылды."; return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete"), Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var student = await context.Students.FindAsync([id], cancellationToken); if (student is null) return NotFound();
        context.Students.Remove(student);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            logger.LogError(exception, "Студентті жою сәтсіз аяқталды: {StudentId}", id);
            TempData["Error"] = "Студентті жою кезінде қате пайда болды.";
            return RedirectToAction(nameof(Details), new { id });
        }
        await imageService.DeleteAsync(student.ProfileImagePath, cancellationToken);
        TempData["Success"] = "Студент жойылды."; return RedirectToAction(nameof(Index));
    }
}
