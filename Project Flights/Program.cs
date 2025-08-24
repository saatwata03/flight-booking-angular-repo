using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.OpenApi.Models;
using static System.Net.WebRequestMethods;
using Project_Flights.Data;
using Project_Flights.Domain.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// Add DbContext
builder.Services.AddDbContext<Entities>(options => 
options.UseSqlServer(builder.Configuration.GetConnectionString("Flights")));

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddSwaggerGen(c =>
{

    c.DescribeAllParametersInCamelCase();

    c.AddServer(new OpenApiServer
    {
        Description = "Development Server",
        Url = "https://localhost:7272"
    });

    c.CustomOperationIds(e => $"{e.ActionDescriptor.RouteValues["action"]} + {e.ActionDescriptor.RouteValues["controller"]}");
});

builder.Services.AddScoped<Entities>();

var app = builder.Build();

var entities = app.Services.CreateScope().ServiceProvider.GetService<Entities>();

entities.Database.EnsureCreated();

var random = new Random();

if(!entities.Flights.Any())
{
    Flight[] flightsToSeed = new Flight[]
{

               new( Guid.NewGuid(),
            "IndiGo",
                    random.Next(200,5000).ToString(),
                    new TimePlace("Kolkata",DateTime.Now.AddHours(random.Next(1,3))),
                    new TimePlace("Delhi",DateTime.Now.AddHours(random.Next(4,6))),
                    random.Next(1,250)),
               new( Guid.NewGuid(),
                    "IndiGo",
                    random.Next(1000,10000).ToString(),
                    new TimePlace("Delhi",DateTime.Now.AddHours(random.Next(7,9))),
                    new TimePlace("Leh",DateTime.Now.AddHours(random.Next(10,12))),
                    random.Next(1,150)),
               new( Guid.NewGuid(),
                    "Vistara",
                    random.Next(200,8000).ToString(),
                    new TimePlace("Kolkata",DateTime.Now.AddHours(random.Next(1,4))),
                    new TimePlace("Vishakhapatnam",DateTime.Now.AddHours(random.Next(5,9))),
                    random.Next(1,250)),
               new( Guid.NewGuid(),
                    "Air India",
                    random.Next(100,3000).ToString(),
                    new TimePlace("Amritsar",DateTime.Now.AddHours(random.Next(1,3))),
                    new TimePlace("Delhi",DateTime.Now.AddHours(random.Next(4,7))),
                    random.Next(1,220)),
               new( Guid.NewGuid(),
                    "Vistara",
                    random.Next(200,6000).ToString(),
                    new TimePlace("Delhi",DateTime.Now.AddHours(random.Next(3,10))),
                    new TimePlace("Goa",DateTime.Now.AddHours(random.Next(11,13))),
                    random.Next(1,250)),
               new( Guid.NewGuid(),
                    "Air India",
                    random.Next(200,4000).ToString(),
                    new TimePlace("Chandigarh",DateTime.Now.AddHours(random.Next(6,10))),
                    new TimePlace("Patna",DateTime.Now.AddHours(random.Next(11,14))),
                    random.Next(1,220))



};
    entities.Flights.AddRange(flightsToSeed);
    entities.SaveChanges();
}




app.UseCors(builder => builder
.WithOrigins("*")
.AllowAnyMethod()
.AllowAnyHeader()
);

app.UseSwagger().UseSwaggerUI();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();


app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.MapFallbackToFile("index.html"); ;

app.Run();
