using weather.DTO;
using Microsoft.EntityFrameworkCore;
using weather.DTO.Interfaces;
using weather.Services;
using Quartz;
using weather.Jobs;
using weather.DAL.Converters.weather.Converters;
using weather.Swagger; // 👈 виправлено

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// HttpClient + Services
builder.Services.AddHttpClient();
builder.Services.AddScoped<IWeatherImportService, WeatherImportService>();
builder.Services.AddScoped<IWeatherQueryService, WeatherQueryService>();

// DbContext
builder.Services.AddDbContext<WeatherDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Quartz
builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey("WeatherJob");
    q.AddJob<WeatherJob>(opts => opts.WithIdentity(jobKey));

    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("WeatherJob-trigger")
        .StartNow()
        .WithCronSchedule("0 0 0 * * ?"));
});
builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

// AutoMapper
builder.Services.AddAutoMapper(typeof(Program));

// Controllers + Json options
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());
    });

builder.Services.AddSwaggerGen(c =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
    c.SchemaFilter<TimeOnlySchemaFilter>();
});

builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
});


var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
