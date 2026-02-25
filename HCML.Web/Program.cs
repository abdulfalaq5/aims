using Aims.Application.Services;
using Aims.DataPersistence;
using Aims.DataPersistence.MappingProfiles;
using HCML.Data;
using HCML.Web.Models;
using HCML.Web.Providers;
using HCML.Web.Providers.QuartzJobs;
using MediatR;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Server.IISIntegration;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Quartz.Impl;
using Quartz.Spi;
using System.Runtime.InteropServices;
using HCML.Web.Hubs;
using Serilog;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddAutoMapper(typeof(MappingProfile), typeof(WebMappingProfile));


builder.Services.AddMediatR(typeof(RiskCalculator));
builder.Services.AddSerilog(builder.Configuration);
Log.Information($"Running OS : {RuntimeInformation.OSDescription}");

var appsettting = builder.Configuration.GetRequiredSection(AimsAppSetting.SectionName)
    .Get<AimsAppSetting>();


Log.Information($">>>>>> Authentication Mode : {AimsAppSetting.Authentication} <<<<<<<");
builder.Services.AddDbContext<AimsDb>(dp => dp.UseSqlServer(appsettting.AIMSDBConnectionString,x=> x.CommandTimeout(30)));
builder.Services.AddResponseCompression();
builder.Services.AddMemoryCache();

//builder.Services.AddTransient<IMapper>(d => config.CreateMapper());

builder.Services.AddAimsServices();
if (AimsAppSetting.Authentication == AuthMode.Windows)
{
    builder.Services.AddSimpleRoleAuthorization<CustomWindowsAuthenticationProvider>();
    builder.Services.Configure<IISServerOptions>(opt =>
    {
        opt.AutomaticAuthentication = true;
        opt.AuthenticationDisplayName = "AIMS";
    });
    builder.Services.AddAuthentication(IISDefaults.AuthenticationScheme);
}

builder.Services.GetConfigs(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<CookiePolicyOptions>(options =>
{
    // This lambda determines whether user consent for non-essential cookies is needed for a given request.
    options.CheckConsentNeeded = context => true;
    options.MinimumSameSitePolicy = SameSiteMode.None;
});


builder.Services.AddRazorPages();
builder.Services
    .ConfigureAudit(builder.Configuration)
    .AddControllersWithViews().AddNewtonsoftJson();
    //.AddControllersWithViews(x => x.AddAudit()).AddNewtonsoftJson();//.SetCompatibilityVersion(CompatibilityVersion.Version_3_0);
//services.AddServerSideBlazor();
builder.Services.AddSignalR();

if (AimsAppSetting.Authentication == AuthMode.Form)
{
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, d =>
    {
        d.LoginPath = new Microsoft.AspNetCore.Http.PathString("/account/login");
        d.SlidingExpiration = true;
        d.ExpireTimeSpan = TimeSpan.FromMinutes(AIMSConfig.Timeout);
        d.LogoutPath = new Microsoft.AspNetCore.Http.PathString("/account/logout");
    });
}

builder.Services.AddSingleton<IJobFactory, CustomQuartzJobFactory>();
builder.Services.AddSingleton<ISchedulerFactory, StdSchedulerFactory>();


builder.Services.AddTransient<AnomaliesRegisterNotification>();
builder.Services.AddTransient<ImportSapNotification>();
builder.Services.AddTransient<ExportWorkPack>();
builder.Services.AddTransient<GenerateWorkPack>();

builder.Services.AddTransient<Runner>();
builder.Services.AddTransient<PipelineRunner>();
builder.Services.AddTransient<CraneRunner>();
builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(AnomaliesRegisterNotification), "AnomaliesRegisterNotification", "0 1 1 * * ?"));
builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(ImportSapNotification), "ImportSapNotification", "0/5 * * * * ?"));
builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(ExportWorkPack), "ExportWorkPack", "0 0 2 * * ?"));
builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(PipelineRunner), "PipelineRunner", "0 1 3 1 * ?"));
builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(Runner), "Runner", "0 1 3 1 * ?"));
builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(CraneRunner), "CraneRunner", "0 1 3 1 * ?"));
builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(GenerateWorkPack), "GenerateWorkPack", "0 1 3 1 * ?"));
//builder.Services.AddSingleton(new JobMetadata(Guid.NewGuid(), typeof(RunDummyJob), nameof(RunDummyJob), "0/10 * * * * ?"));

builder.Services.AddHostedService<CustomQuartzHostedService>();
builder.Services.AddJobs(builder.Configuration);
builder.Services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();
});
builder.Services.AddQuartzHostedService(opt =>
{
    opt.WaitForJobsToComplete=true;
});
builder.Services.AddHealthChecksUI()
    .AddInMemoryStorage();
    //.AddSqlServerStorage(appsettting.AIMSDBConnectionString);

builder.Services
    .AddHealthChecks()
    .AddCheck<AimsHealthCheck>("aims-check")
    .AddDbContextCheck<AimsDb>("DbContext-Check");

/*
 *
 * DEFAULT
 */
var app = builder.Build();

// Rotativa.AspNetCore.RotativaConfiguration.Setup((Microsoft.AspNetCore.Hosting.IHostingEnvironment)app.Environment);


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    //app.UseHsts();
}
if(app.Environment.IsDevelopment()){
    // redirect to https only in dev.
    app.UseHttpsRedirection();
}
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.MapHub<NotificationHub>("/notificationhub");
app.UseEndpoints(x =>
{
    x.MapHealthChecks("/healthz", new HealthCheckOptions
    {
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });
    x.MapHealthChecksUI(x =>
    {
        x.UIPath = "/health";
    });
});

app.Run();
