using System.Text.Json.Serialization;
using FluentValidation;
using HiveMind.Server;
using HiveMind.Server.Domain.DroneManager;
using HiveMind.Server.Domain.Scheduler.DataProvider;
using HiveMind.Server.Endpoints;
using HiveMind.Server.HostedServices;
using HiveMind.Server.Hubs;
using HiveMind.Server.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Register the DbContext service
builder.Services.AddDbContext<SqliteDBContext>(options => options.UseSqlite(SqliteDBContext.GetDataBaseConnectionString()));

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IStationService, StationService>();
builder.Services.AddScoped<ILibraryService, LibraryService>();
builder.Services.AddScoped<IMediaItemService, MediaItemService>();
builder.Services.AddScoped<IShowService,ShowService>();
builder.Services.AddScoped<ITagService, TagsService>();
builder.Services.AddScoped<IQueryService, QueryService>();
builder.Services.AddScoped<ISettingService, SettingsService>();
builder.Services.AddScoped<IProgramStrategyService, ProgramStrategyService>();
builder.Services.AddScoped<IBatchService, BatchService>();
builder.Services.AddScoped<ITransitionTemplateService, TransitionTemplateService>();
builder.Services.AddScoped<ISchedulingService,ScheduleService>();
builder.Services.AddScoped<IDroneService, DroneService>();
builder.Services.AddScoped<IProgramRotationService, ProgramRotationService>();
builder.Services.AddScoped<IProgramStrategyLineupService, ProgramStrategyLineupService>();
builder.Services.AddScoped<IProgramEventService, ProgramEventService>();
builder.Services.AddScoped<ILineupService, LineupService>();
builder.Services.AddScoped<IBatchResultService, BatchResultService>();
builder.Services.AddScoped<IBatchService, BatchService>();

builder.Services.AddScoped<ScheduleDataProvider>();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddHostedService<SchedulingBackgroundService>();
builder.Services.AddHostedService<MediaImporterBackgroundService>();

builder.Services.AddSingleton<ImportStatusService>();
builder.Services.AddSingleton<SchedulerStatusService>();
builder.Services.AddSingleton<DroneManagerService>();

builder.Services.AddSignalR().AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var context = services.GetRequiredService<SqliteDBContext>();
    if (context.Database.GetPendingMigrations().Any())
    {
        context.Database.Migrate();
    }
}

app.UseDefaultFiles();
app.MapStaticAssets();

// Hub for front end
app.MapHub<BackgroundServiceHub>("/hubs/services");
// Hub for drone management
app.MapHub<DroneManagerHub>("/hubs/drone");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

EndPointMapper.Map(app);

app.MapFallbackToFile("/index.html");

app.Run();