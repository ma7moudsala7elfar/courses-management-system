using Microsoft.EntityFrameworkCore;
using MVC6.BLL.Services.Interfaces;
using MVC6.DAL.Models.Data;
using MVC6.DAL.Repositories;
using MVC6.DAL.Repositories.Interfaces;
using MVC6.UI.Configs;
using MVC6.BLL.Services;

#region Services

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("MVC6.UI")
    )
);
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.Configure<PageSettings>(builder.Configuration.GetSection(nameof(PageSettings)));
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IInstructorService, InstructorService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IGradeService, GradeService>();



var app = builder.Build(); 
#endregion

#region MiddleWares
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run(); 
#endregion
