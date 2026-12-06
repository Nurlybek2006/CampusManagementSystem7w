using CampusManagementSystem.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace CampusManagementSystem.ViewModels;

public class CreateStudentViewModel
{
    [Required(ErrorMessage = "Атын енгізіңіз.")]
    [StringLength(50)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегін енгізіңіз.")]
    [StringLength(50)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығын енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Электрондық пошта дұрыс емес.")]
    [Display(Name = "Электрондық пошта")]
    public string? Email { get; set; }

    [Range(1, 6)]
    [Display(Name = "Курс")]
    public int Course { get; set; } = 1;

    [Display(Name = "Профиль суреті")]
    public IFormFile? ProfileImage { get; set; }
}

public sealed class EditStudentViewModel : CreateStudentViewModel
{
    public int Id { get; set; }
    public string? ExistingImagePath { get; set; }
}

public sealed class StudentIndexViewModel
{
    public IReadOnlyList<Student> Students { get; init; } = [];
    public string? SearchString { get; init; }
    public int CurrentPage { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
    public int FirstItemIndex => TotalCount == 0 ? 0 : (CurrentPage - 1) * PageSize + 1;
    public int LastItemIndex => Math.Min(CurrentPage * PageSize, TotalCount);
}

public sealed class DashboardViewModel
{
    public int TotalStudents { get; init; }
    public int SpecialtyCount { get; init; }
    public int WithAvatarCount { get; init; }
    public int WithoutAvatarCount => TotalStudents - WithAvatarCount;
}
