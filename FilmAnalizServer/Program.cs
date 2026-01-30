using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAntiforgery();

app.MapGet("/generate-token", (
    IAntiforgery antiforgery,
    HttpContext httpContext) =>
new { antiforgery.GetAndStoreTokens(httpContext).RequestToken });

app.MapPost("/upload-file", async (
    IFormFile file,
    [FromForm(Name = "__RequestVerificationToken")] string token) =>
{
    var directory = $"{Environment.CurrentDirectory}/Files";
    if (!Directory.Exists(directory))
    {
        Directory.CreateDirectory(directory);
    }

    var fullFilePath = $"{directory}/{file.FileName}";

    if (!File.Exists(fullFilePath))
    {
        using var filestream = File.Create(fullFilePath);
        await file.CopyToAsync(filestream);
        return new { Success = true };
    }
    return new { Success = false };
});

app.MapPost("/upload-files", async (
    IFormFileCollection fileCollection,
    [FromForm(Name = "__RequestVerificationToken")] string token

     ) =>
{
    var directory = $"{Environment.CurrentDirectory}/Files";
    if (!Directory.Exists(directory))
    {
        Directory.CreateDirectory(directory);
    }

    var anyUploadSuccesful = false;

    foreach (var file in fileCollection)
    {
        var fullFilePath = $"{directory}/{file.FileName}";

        if (!File.Exists(fullFilePath))
        {
            using var filestream = File.Create(fullFilePath);
            await file.CopyToAsync(filestream);
            anyUploadSuccesful = true;
        }
    }


    return new { Success = anyUploadSuccesful };
}
);
app.MapPost("/text-oku", async (HttpRequest request) =>
{
    // 1. Dosya var mý kontrol et
    if (!request.HasFormContentType || request.Form.Files.Count == 0)
        return Results.BadRequest("Dosya yüklemeyi unuttun reis.");

    // 2. Ýsim takýntýsý olmadan ÝLK dosyayý seç
    var file = request.Form.Files[0];

    // 3. Dosyayý okumak için bir "Okuyucu" (Reader) oluþtur
    // OpenReadStream: Dosyayý kaydetmeden direkt hafýzadan okur.
    using var stream = file.OpenReadStream();
    using var reader = new StreamReader(stream);

    // 4. Baþtan sona kadar tüm yazýyý string'e çevir
    string okunanMetin = await reader.ReadToEndAsync();

    // 5. Sonucu dön
    return Results.Ok(new
    {
        Basarili = true,
        DosyaAdi = file.FileName,
        Icerik = okunanMetin
    });
})
.DisableAntiforgery();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
