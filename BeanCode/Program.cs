using BeanCode.Core.Entity;
using BeanCode.Core.Interfaces;
using BeanCode.Core.Services;
using BeanCode.Data.Context;
using BeanCode.Data.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BeanCode
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddAuthentication("Cookies").AddCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; 
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(30);
                options.SlidingExpiration = true;
                options.LoginPath = "/register";
                options.AccessDeniedPath = "/accessdenied";
            });

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddMemoryCache();
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ApplicationContext>();

            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IRepository<Organization>, BaseRepository<Organization>>();
            builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
            builder.Services.AddScoped<IOrderPartRepository, OrderPartRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddScoped<IRepository<ProductMovement>, BaseRepository<ProductMovement>>();
            builder.Services.AddScoped<IRepository<Product>, BaseRepository<Product>>();
            builder.Services.AddScoped<IdentityService>();
            builder.Services.AddScoped<ReportService>();
            builder.Services.AddScoped<OrganizationService>();
            builder.Services.AddScoped<OrderService>();
            builder.Services.AddScoped<WarehouseService>();
            builder.Services.AddScoped<AuthorizationService>();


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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
