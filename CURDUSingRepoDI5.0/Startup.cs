using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CURDUSingRepoDI5._0.Models;
using CURDUSingRepoDI5._0.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CURDUSingRepoDI5._0
{
    public class Startup
    {
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        IConfiguration _config;
        public Startup(IConfiguration configuration)
        { 
          this._config = configuration;
        }
        public void ConfigureServices(IServiceCollection services)
        {
            
            services.AddDbContextPool<CompanyContext>(opt=>opt.UseLazyLoadingProxies().UseSqlServer(this._config.GetConnectionString("scon")));
            services.AddControllersWithViews();

            services.AddScoped<IEmp, EmpRepo>();
            services.AddScoped<IDept, DeptRepo>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            
            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDefaultControllerRoute();
            });
        }
    }
}
