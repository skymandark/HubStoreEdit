using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AutoMapper;
using HubStore.Helpers;
using HubStore.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Repository;
using Service.Extensions;
using StackExchange.Profiling.Storage;
using Service.HubStore.Services;

namespace HubStore
{
    public class Startup
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public Startup(IConfiguration configuration, IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            Configuration = configuration;
        }

        public static IConfiguration Configuration { get; private set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.ConfigureIdentityServer(_webHostEnvironment, Configuration); //Configure IdentityServer Here
            services.AddDistributedMemoryCache();
           
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(10);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.Name = ".HubStore.Session";
            });

            //services.AddScoped<AuthorizedAction>();
            //services.AddHttpContextAccessor();

            // ⭐ تعديل CookiePolicyOptions
            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => false; // ← غيرت من true
                options.MinimumSameSitePolicy = SameSiteMode.Lax; // ← غيرت من None
                options.Secure = CookieSecurePolicy.SameAsRequest;
            });

            services.AddCors(o => o.AddPolicy("MyPolicy", builder => { builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader(); }));
            services.AddHttpContextAccessor();
            services.AddControllersWithViews().AddRazorRuntimeCompilation();
            services.AddMvc(opts => {
                opts.Filters.Add(new AutoLogAttribute());
            }).SetCompatibilityVersion(CompatibilityVersion.Latest).AddControllersAsServices();
            services.AddControllers().AddNewtonsoftJson(options => { options.SerializerSettings.ContractResolver = new DefaultContractResolver(); });
            services.AddSingleton(Configuration);
            services.AddAuthorization();
            services.AddRazorPages();
            services.AddSignalR();
            var mappingConfig = new MapperConfiguration(mc => { mc.AddProfile(new MappingProfile()); });

            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);

            services.Configure<FormOptions>(options =>
            {
                options.ValueCountLimit = 200000;
                options.ValueLengthLimit = 1024 * 1024 * 100;
            });

            services.AddMiniProfiler(options =>
            {
                options.RouteBasePath = "/profiler";
                ((MemoryCacheStorage)options.Storage).CacheDuration = TimeSpan.FromMinutes(60);
                options.SqlFormatter = new StackExchange.Profiling.SqlFormatters.InlineFormatter();
                options.TrackConnectionOpenClose = true;
            }).AddEntityFramework();

            services.AddDependencyInjection(Configuration);
            //Add Dependency Injection Services

        }


        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            UpdateDatabase(app);

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseCors("MyPolicy");
            app.UseStaticFiles();
            app.UseRouting();

            // ⭐⭐⭐ الترتيب الصحيح للـ Middleware
            // 1. CookiePolicy أولاً
            app.UseCookiePolicy();

            // 2. Session ثانياً
            app.UseSession();

            // 3. Authentication ثالثاً
            app.UseAuthentication();

            // 4. Authorization رابعاً
            app.UseAuthorization();

            app.UseMiniProfiler();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapRazorPages();
                endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapHub<RealTimeHub>("/RealTimeHub");
            });
        }

        private static void UpdateDatabase(IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices
                .GetRequiredService<IServiceScopeFactory>()
                .CreateScope();
            using var context = serviceScope.ServiceProvider.GetService<ApplicationDbContext>();
            context.Database.Migrate();
        }
    }
}