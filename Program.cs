using Microsoft.EntityFrameworkCore;
using PastaneAnalytics.Data;
using PastaneAnalytics.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<PastaneDbContext>(options =>
    options.UseInMemoryDatabase("PastaneDb"));

// Services
builder.Services.AddScoped<IForecastService, ForecastService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<ICustomerSegmentationService, CustomerSegmentationService>();
builder.Services.AddScoped<DataSeedService>();

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var seedService = scope.ServiceProvider.GetRequiredService<DataSeedService>();
    await seedService.SeedDataAsync();
    
    // Müşteri segmentasyonunu hesapla
    var segmentationService = scope.ServiceProvider.GetRequiredService<ICustomerSegmentationService>();
    await segmentationService.SegmentCustomersAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

