using CustomerLeadManagerAPI.Middleware;
using CustomerLeadManagerBusinessService.Implementation;
using CustomerLeadManagerBusinessService.Interfaces;
using CustomerLeadManagerDataService;
using CustomerLeadManagerDataService.Implementation;
using CustomerLeadManagerDataService.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("CrmDb"));

builder.Services.AddScoped<ILeadImageService, LeadImageService>();
builder.Services.AddScoped<ICustomerImageService, CustomerImageService>();
builder.Services.AddScoped<ILeadDataService, LeadDataService>();
builder.Services.AddScoped<ICustomerDataService, CustomerDataService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// First in line, so it also covers everything registered below.
app.UseMiddleware<ExceptionHandling>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    DataSeeder.Seed(scope.ServiceProvider.GetRequiredService<AppDbContext>());
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Lets the test project start the app.
public partial class Program;
