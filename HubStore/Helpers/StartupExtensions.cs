using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Repository;
using Repository.IdentityData;
using Service.HubStore.Helpers;

namespace HubStore.Helpers
{
    public static class StartupExtensions
    {
        public static IServiceCollection AddDependencyInjection(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.InjectMyServices(configuration);
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            try
            {
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("HubStore")));
            }
            catch (Exception e)
            {
                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("HubStore2")));
                Console.WriteLine(e);
            }
            return services;
        }

        public static void ConfigureIdentityServer(this IServiceCollection services, IWebHostEnvironment webHostEnvironment, IConfiguration configuration)
        {
            ApplicationIdentityDbContext.ConnectionString = configuration.GetConnectionString("IdentityServer");

            services.AddDbContext<ApplicationIdentityDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("IdentityServer")));

            services.AddIdentity<UserIdentity, UserIdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = false;

                // ⭐ إعدادات Sign In
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedAccount = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;

                // ⭐ إعدادات User
                options.User.RequireUniqueEmail = false;
            })
            .AddEntityFrameworkStores<ApplicationIdentityDbContext>()
            .AddDefaultTokenProviders();

            // ⭐⭐⭐ إعدادات Cookie المحدّثة
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";

                // ⭐ Cookie Settings
                options.Cookie.Name = ".AspNetCore.Identity.Application";
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true; // ← مهم جداً
                options.Cookie.SameSite = SameSiteMode.Lax; // ← مهم
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

                // ⭐ Expiration Settings
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(30); // ← زوّدت من يوم لـ 30 يوم

                // ⭐ Return URL Settings
                options.ReturnUrlParameter = "returnUrl";

                // ⭐ Events للـ Debugging (اختياري - يمكن حذفهم بعد حل المشكلة)
                options.Events = new CookieAuthenticationEvents
                {
                    OnSigningIn = async context =>
                    {
                        System.Diagnostics.Debug.WriteLine($"🔐 OnSigningIn: {context.Principal?.Identity?.Name}");
                        await Task.CompletedTask;
                    },
                    OnSignedIn = async context =>
                    {
                        System.Diagnostics.Debug.WriteLine($"✅ OnSignedIn: {context.Principal?.Identity?.Name}");
                        await Task.CompletedTask;
                    },
                    OnValidatePrincipal = async context =>
                    {
                        System.Diagnostics.Debug.WriteLine($"🔍 OnValidatePrincipal: {context.Principal?.Identity?.Name}");
                        await Task.CompletedTask;
                    }
                };
            });
        }

        public static void AddScopedFromAssembly(this IServiceCollection services, Assembly assembly)
        {
            var allServices = assembly.GetTypes().Where(p =>
                p.GetTypeInfo().IsClass &&
                !p.GetTypeInfo().IsAbstract);
            foreach (var type in allServices)
            {
                var allInterfaces = type.GetInterfaces();
                var mainInterfaces = allInterfaces.Except
                    (allInterfaces.SelectMany(t => t.GetInterfaces()));
                foreach (var itype in mainInterfaces)
                {
                    services.AddScoped(itype, type);
                    // if you want you can pass lifetime as a parameter
                }
            }
        }
    }
}