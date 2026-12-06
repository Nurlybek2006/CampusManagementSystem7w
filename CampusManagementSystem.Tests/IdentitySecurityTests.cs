using CampusManagementSystem.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace CampusManagementSystem.Tests;

public sealed class IdentitySecurityTests
{
    [Fact] public void Logout_IsPostOnly() { var m=typeof(AccountController).GetMethod("Logout")!; Assert.NotNull(m.GetCustomAttributes(typeof(HttpPostAttribute),true).SingleOrDefault()); }
    [Fact] public void Logout_UsesAntiForgery() { var m=typeof(AccountController).GetMethod("Logout")!; Assert.NotNull(m.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute),true).SingleOrDefault()); }
    [Fact] public void Logout_RequiresLogin() { var m=typeof(AccountController).GetMethod("Logout")!; Assert.NotNull(m.GetCustomAttributes(typeof(AuthorizeAttribute),true).SingleOrDefault()); }
    [Fact] public void RegisterPost_UsesAntiForgery() { var m=typeof(AccountController).GetMethods().Single(x=>x.Name=="Register"&&x.GetCustomAttributes(typeof(HttpPostAttribute),true).Any()); Assert.NotNull(m.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute),true).SingleOrDefault()); }
    [Fact] public void LoginPost_UsesAntiForgery() { var m=typeof(AccountController).GetMethods().Single(x=>x.Name=="Login"&&x.GetCustomAttributes(typeof(HttpPostAttribute),true).Any()); Assert.NotNull(m.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute),true).SingleOrDefault()); }
}
