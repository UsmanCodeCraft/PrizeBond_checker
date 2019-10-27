using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetCore.AutoRegisterDi;
using Prizbo.Data;
using Prizbo.Repositories;
using Prizbo.Services;

namespace Prizbo.WebApp
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            var repositoryAssemblyToScan = Assembly.GetAssembly(typeof(PrizeBondRepository));
            services.RegisterAssemblyPublicNonGenericClasses(repositoryAssemblyToScan)
              .Where(c => c.Name.EndsWith("Repository"))
              .AsPublicImplementedInterfaces(ServiceLifetime.Scoped);

            var serviceAssemblyToScan = Assembly.GetAssembly(typeof(PrizeBondManager));
            services.RegisterAssemblyPublicNonGenericClasses(serviceAssemblyToScan)
              .Where(c => c.Name.EndsWith("Manager"))
              .AsPublicImplementedInterfaces(ServiceLifetime.Scoped);

            services.AddScoped<DbContext, DataContext>();
            
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Latest);

            services.AddAntiforgery();
            services.AddAutoMapper();
            services.AddDbContext<DataContext>(opt => opt.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")).EnableSensitiveDataLogging());
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
