using Microsoft.EntityFrameworkCore;
using MusicLibraryApp.Application.Interfaces;
using MusicLibraryApp.Infrastructure.Data;
using MusicLibraryApp.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<MusicLibraryDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services.AddScoped<ISongRepository, SongRepository>();

builder.Services.AddControllersWithViews();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Song}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
