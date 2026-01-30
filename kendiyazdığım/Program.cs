using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAntiforgery();

var app = builder.Build();

app.MapGet("generate-token",
    (IAntiforgery antiforgery, HttpContext httpContext) =>
 new { antiforgery.GetAndStoreTokens(httpContext).RequestToken });

app.MapPost("/upload-file", async (
    IFormFile file,
    [FromForm(Name = "__RequestVerificationToken")] string token) =>













// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
