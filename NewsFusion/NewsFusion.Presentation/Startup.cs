using System.Globalization;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using NewsFusion.Application;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.CrossCutting.Cache;
using NewsFusion.CrossCutting.Logger;
using NewsFusion.Infrastructure;
using Serilog;

namespace NewsFusion;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddOpenApi();
        services.AddDbContext<NewsFusionDbContext>(options =>
            options.UseSqlite("Data Source=newsfusion.db"));
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, MemoryCacheService>();
        

        services.AddLocalization(options => options.ResourcesPath = "Resources");
        services.AddControllers()
            .AddFluentValidation(fv =>
            {
                fv.RegisterValidatorsFromAssemblyContaining<GetArticlesOrderedByDateRequestValidator>();
            });
        
        services.AddSingleton(Log.Logger);
        services.AddSingleton(typeof(IAppLogger<>), typeof(SerilogAppLogger<>));



        InfrastructureServiceCollectionExtensions.AddInfrastructureServices(services);
        ApplicationServiceCollectionExtensions.AddApplicationServices(services);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        var supportedCultures = new[] { new CultureInfo("en"), new CultureInfo("fa") };
        var localizationOptions = new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("en"),
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures
        };
        app.UseRequestLocalization(localizationOptions);
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => { c.SwaggerEndpoint("/swagger/v1/swagger.json", "NewsFusion API V1"); });
        }


        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
    }
}