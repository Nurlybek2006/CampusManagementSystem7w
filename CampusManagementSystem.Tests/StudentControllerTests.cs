using CampusManagementSystem.Controllers;
using CampusManagementSystem.Data;
using CampusManagementSystem.Models;
using CampusManagementSystem.Services.Interfaces;
using CampusManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace CampusManagementSystem.Tests;

public sealed class StudentControllerTests
{
    [Theory]
    [InlineData("Aruzhan", 1)]
    [InlineData("Surname7", 1)]
    [InlineData("Ақпараттық жүйелер", 7)]
    [InlineData("  Aruzhan  ", 1)]
    [InlineData("табылмайды", 0)]
    public async Task Search_FiltersOnServer(string term, int expected)
    {
        await using var context = CreateContext();
        var controller = CreateController(context);
        var view = Assert.IsType<ViewResult>(await controller.Index(term));
        Assert.Equal(expected, Assert.IsType<StudentIndexViewModel>(view.Model).TotalCount);
    }

    [Fact] public async Task EmptySearch_ReturnsAll() { await using var c=CreateContext(); var m=await Model(c,null); Assert.Equal(20,m.TotalCount); }
    [Fact] public async Task Page_HasAtMostFiveRows() { await using var c=CreateContext(); var m=await Model(c,null); Assert.Equal(5,m.Students.Count); }
    [Fact] public async Task SecondPage_StartsWithSixthId() { await using var c=CreateContext(); var m=await Model(c,null,2); Assert.Equal(6,m.Students[0].Id); }
    [Fact] public async Task LastPage_IsFourthPage() { await using var c=CreateContext(); var m=await Model(c,null,4); Assert.Equal(4,m.CurrentPage); }
    [Fact] public async Task Search_IsPreserved() { await using var c=CreateContext(); var m=await Model(c,"Ақпараттық жүйелер",2); Assert.Equal("Ақпараттық жүйелер",m.SearchString); }
    [Theory]
    [InlineData(0,1)] [InlineData(-12,1)] [InlineData(999,4)]
    public async Task PageNumber_IsClamped(int requested,int expected) { await using var c=CreateContext(); var m=await Model(c,null,requested); Assert.Equal(expected,m.CurrentPage); }
    [Fact] public async Task Rows_AreOrderedById() { await using var c=CreateContext(); var m=await Model(c,null,2); Assert.Equal(m.Students.OrderBy(x=>x.Id).Select(x=>x.Id),m.Students.Select(x=>x.Id)); }
    [Fact] public async Task EmptyResult_HasZeroPages() { await using var c=CreateContext(); var m=await Model(c,"none"); Assert.Equal(0,m.TotalPages); Assert.Empty(m.Students); }
    [Fact] public async Task FirstPage_HasNoPreviousPage() { await using var c=CreateContext(); Assert.False((await Model(c,null)).HasPreviousPage); }
    [Fact] public async Task FinalPage_HasNoNextPage() { await using var c=CreateContext(); Assert.False((await Model(c,null,4)).HasNextPage); }
    [Fact] public async Task ItemRange_IsCorrect() { await using var c=CreateContext(); var m=await Model(c,null,2); Assert.Equal(6,m.FirstItemIndex); Assert.Equal(10,m.LastItemIndex); }
    [Fact] public async Task Details_MissingStudentReturnsNotFound() { await using var c=CreateContext(); Assert.IsType<NotFoundResult>(await CreateController(c).Details(999,CancellationToken.None)); }
    [Fact] public async Task Details_ExistingStudentReturnsView() { await using var c=CreateContext(); Assert.IsType<ViewResult>(await CreateController(c).Details(1,CancellationToken.None)); }
    [Fact] public void Controller_RequiresAuthorization() { Assert.NotNull(typeof(StudentsController).GetCustomAttributes(typeof(AuthorizeAttribute),true).SingleOrDefault()); }
    [Theory]
    [InlineData("Create")] [InlineData("Edit")] [InlineData("Delete")]
    public void AdminMutations_RequireAdminRole(string action)
    {
        var methods=typeof(StudentsController).GetMethods().Where(m=>m.Name==action);
        Assert.All(methods,m=>Assert.Contains(m.GetCustomAttributes(typeof(AuthorizeAttribute),true).Cast<AuthorizeAttribute>(),a=>a.Roles=="Admin"));
    }
    [Fact] public void DeletePost_UsesAntiForgery() { var m=typeof(StudentsController).GetMethod("DeleteConfirmed")!; Assert.NotNull(m.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute),true).SingleOrDefault()); }
    [Fact] public void CreatePost_UsesAntiForgery() { var m=typeof(StudentsController).GetMethods().Single(x=>x.Name=="Create"&&x.GetCustomAttributes(typeof(HttpPostAttribute),true).Any()); Assert.NotNull(m.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute),true).SingleOrDefault()); }
    [Fact] public void EditPost_UsesAntiForgery() { var m=typeof(StudentsController).GetMethods().Single(x=>x.Name=="Edit"&&x.GetCustomAttributes(typeof(HttpPostAttribute),true).Any()); Assert.NotNull(m.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute),true).SingleOrDefault()); }
    [Theory]
    [InlineData("Create")]
    [InlineData("Edit")]
    public void UploadRequestLimit_AllowsMultipartOverhead(string action)
    {
        var method=typeof(StudentsController).GetMethods().Single(x=>x.Name==action&&x.GetCustomAttributes(typeof(HttpPostAttribute),true).Any());
        var limit=Assert.Single(method.GetCustomAttributes(typeof(RequestSizeLimitAttribute),true).Cast<RequestSizeLimitAttribute>());
        var metadata=(Microsoft.AspNetCore.Http.Metadata.IRequestSizeLimitMetadata)limit;
        Assert.True(metadata.MaxRequestBodySize > CampusManagementSystem.Services.ProfileImageService.MaxFileSize);
    }

    private static async Task<StudentIndexViewModel> Model(ApplicationDbContext context,string? search,int page=1)
        => Assert.IsType<StudentIndexViewModel>(Assert.IsType<ViewResult>(await CreateController(context).Index(search,page)).Model);
    private static StudentsController CreateController(ApplicationDbContext context) => new(context,new StubImages(),NullLogger<StudentsController>.Instance);
    private static ApplicationDbContext CreateContext()
    {
        var options=new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var context=new ApplicationDbContext(options);
        for(var i=1;i<=20;i++) context.Students.Add(new Student{Id=i,FirstName=i==3?"Aruzhan":$"Name{i}",LastName=$"Surname{i}",Specialty=i<=7?"Ақпараттық жүйелер":"Data Science",Course=1});
        context.SaveChanges(); return context;
    }
    private sealed class StubImages:IProfileImageService
    {
        public Task<ProfileImageResult> SaveAsync(IFormFile file,CancellationToken cancellationToken=default)=>Task.FromResult(ProfileImageResult.Success("/uploads/students/test.png"));
        public Task DeleteAsync(string? relativePath,CancellationToken cancellationToken=default)=>Task.CompletedTask;
    }
}
