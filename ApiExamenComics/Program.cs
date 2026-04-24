using ApiExamenComics.Helpers;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddTransient<HelperPathProvider>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();


app.MapOpenApi();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.MapScalarApiReference();

app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});

app.UseAuthorization();

app.MapControllers();

app.Run();
