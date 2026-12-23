using ValidationTrack.Services;
using Microsoft.EntityFrameworkCore;
using ValidationTrack.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Create a project service for each web request.
builder.Services.AddScoped<ValidationProjectService>();
// Handles saving and retrieving test cases.
builder.Services.AddScoped<TestCaseService>();
// Handles saving and retrieving validation issues.
builder.Services.AddScoped<ValidationIssueService>();
// Register the SQL Server database connection.
builder.Services.AddDbContext<ValidationTrackContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ValidationProject}/{action=Index}/{id?}");

app.Run();
