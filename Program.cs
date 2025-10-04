using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project_of_Field_Training.Models;
using Project_of_Field_Training.Repository;

namespace Project_of_Field_Training
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDbContext>(optionBuilder =>
            {
                optionBuilder.UseSqlServer(builder.Configuration.GetConnectionString("SQLConfiguration"));
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.Password.RequireDigit = true;
                option.Password.RequireLowercase = false;
                option.Password.RequireNonAlphanumeric = false;
                option.Password.RequireUppercase = false;
            })
                .AddEntityFrameworkStores<AppDbContext>();

            //Costume Service
            // new Object for each Request
            builder.Services.AddScoped<IStudentRepository, StudentRepository>();
            builder.Services.AddScoped<IAdministrationRepository, AdministrationRepository>();
            builder.Services.AddScoped<INoteRepository, NoteRepository>();
            // new Object for all Server
            //builder.Services.AddSingleton<IStudentRepository, StudentRepository>();

            // new Object for each inject
            //builder.Services.AddTransient<IStudentRepository, StudentRepository>();

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication(); // read Cookie

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
