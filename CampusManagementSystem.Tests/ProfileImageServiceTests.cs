using CampusManagementSystem.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using SkiaSharp;
using Xunit;

namespace CampusManagementSystem.Tests;

public sealed class ProfileImageServiceTests : IDisposable
{
    private readonly string _root=Path.Combine(Path.GetTempPath(),"campus-tests-"+Guid.NewGuid().ToString("N"));

    [Theory]
    [InlineData("photo.jpg","image/jpeg",SKEncodedImageFormat.Jpeg)]
    [InlineData("photo.png","image/png",SKEncodedImageFormat.Png)]
    public async Task ValidImage_IsAccepted(string name,string mime,SKEncodedImageFormat format)
    {
        var result=await Service().SaveAsync(Form(Image(format),name,mime));
        Assert.True(result.Succeeded); Assert.StartsWith("/uploads/students/",result.RelativePath);
    }
    [Fact] public async Task OversizedFile_IsRejected() { var b=new byte[ProfileImageService.MaxFileSize+1]; var r=await Service().SaveAsync(Form(b,"x.png","image/png")); Assert.False(r.Succeeded); Assert.Contains("2 МБ",r.Error); }
    [Fact] public async Task UnsupportedExtension_IsRejected() { var r=await Service().SaveAsync(Form(Image(SKEncodedImageFormat.Png),"x.gif","image/png")); Assert.False(r.Succeeded); }
    [Fact] public async Task FakePng_IsRejected() { var r=await Service().SaveAsync(Form("not png"u8.ToArray(),"x.png","image/png")); Assert.False(r.Succeeded); }
    [Fact] public async Task WrongMime_IsRejected() { var r=await Service().SaveAsync(Form(Image(SKEncodedImageFormat.Png),"x.png","image/jpeg")); Assert.False(r.Succeeded); }
    [Fact] public async Task EmptyFile_IsRejected() { var r=await Service().SaveAsync(Form([],"x.png","image/png")); Assert.False(r.Succeeded); }
    [Fact] public async Task FileName_IsGuidBased() { var r=await Service().SaveAsync(Form(Image(SKEncodedImageFormat.Png),"../../evil.png","image/png")); Assert.Matches(@"^/uploads/students/[0-9a-f]{32}\.png$",r.RelativePath!); }
    [Fact] public async Task SavedImage_IsReencoded() { var r=await Service().SaveAsync(Form(Image(SKEncodedImageFormat.Jpeg),"x.jpg","image/jpeg")); Assert.True(File.Exists(Path.Combine(_root,"wwwroot",r.RelativePath!.TrimStart('/').Replace('/',Path.DirectorySeparatorChar)))); }
    [Fact] public async Task Delete_RemovesOwnedImage() { var s=Service(); var r=await s.SaveAsync(Form(Image(SKEncodedImageFormat.Png),"x.png","image/png")); await s.DeleteAsync(r.RelativePath); Assert.False(File.Exists(Path.Combine(_root,"wwwroot",r.RelativePath!.TrimStart('/').Replace('/',Path.DirectorySeparatorChar)))); }
    [Fact] public async Task Delete_IgnoresTraversal() { var outside=Path.Combine(_root,"outside.png"); Directory.CreateDirectory(_root); await File.WriteAllTextAsync(outside,"safe"); await Service().DeleteAsync("/uploads/students/../../outside.png"); Assert.True(File.Exists(outside)); }

    private ProfileImageService Service() { Directory.CreateDirectory(Path.Combine(_root,"wwwroot")); return new(new Env{WebRootPath=Path.Combine(_root,"wwwroot"),ContentRootPath=_root},NullLogger<ProfileImageService>.Instance); }
    private static IFormFile Form(byte[] bytes,string name,string mime)=>new FormFile(new MemoryStream(bytes),0,bytes.Length,"ProfileImage",name){Headers=new HeaderDictionary(),ContentType=mime};
    private static byte[] Image(SKEncodedImageFormat format) { using var bitmap=new SKBitmap(12,12); bitmap.Erase(SKColors.Blue); using var image=SKImage.FromBitmap(bitmap); using var data=image.Encode(format,90); return data.ToArray(); }
    public void Dispose() { if(Directory.Exists(_root)) Directory.Delete(_root,true); }
    private sealed class Env:IWebHostEnvironment
    {
        public string ApplicationName{get;set;}="Tests"; public IFileProvider WebRootFileProvider{get;set;}=new NullFileProvider(); public string WebRootPath{get;set;}=""; public string EnvironmentName{get;set;}="Testing"; public string ContentRootPath{get;set;}=""; public IFileProvider ContentRootFileProvider{get;set;}=new NullFileProvider();
    }
}
