using Microsoft.EntityFrameworkCore;
using Web_Ahmed_Atef_524072_W2.Models;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Implementations;
using Web_Ahmed_Atef_524072_W2.RepositryPattern.Interfaces;

namespace Web_Ahmed_Atef_524072_W2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<AppDBContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("conn")));
            builder.Services.AddScoped<IUserRepo, UserRepo>();
            builder.Services.AddScoped<IDriverRepo, DriverRepo>();
            builder.Services.AddScoped<IVehicleTypeRepo, VehicleTypeRepo>();
            builder.Services.AddScoped<IRideRepo, RideRepo>();
            // Add services to the container.
            builder.Services.AddControllersWithViews();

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
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
