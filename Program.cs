using SmartHotelApi.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Logging;
using SmartHotelApi.Data;
using Microsoft.EntityFrameworkCore;
using SmartHotelApi.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args); //create app
builder.Services.AddControllers();

builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("HotelDb")));


var jwtSettings = builder.Configuration.GetSection("Jwt");

var key = Encoding.UTF8.GetBytes(
    jwtSettings["Key"]!
);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, // Checks who issued the token
        ValidateAudience = true, //Checks who the token is intended for
        ValidateLifetime = true, //Checks whether the token has expired
        ValidateIssuerSigningKey = true, //Verifies the token signature

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(key),

        ClockSkew = TimeSpan.Zero  //Removes the default expiry time tolerance
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ReservationsOnly", policy =>
    {
        policy.RequireClaim("Department", "Reservations");
    });
});
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes =
            new Dictionary<string, IOpenApiSecurityScheme>
            {
                ["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    In = ParameterLocation.Header,
                    BearerFormat = "JWT",
                    Description = "Enter your JWT access token."
                }
            };

        foreach (var operation in document.Paths.Values
                     .SelectMany(path => path.Operations))
        {
            operation.Value.Security ??= [];

            operation.Value.Security.Add(
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference(
                        "Bearer", document)] = []
                });
        }

        return Task.CompletedTask;
    });
});
builder.Services.AddScoped<HotelBookingService>();
builder.Services.AddScoped<IHotelRepository, HotelRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


var app = builder.Build(); //building
app.UseCors("ReactFrontend");
app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "SmartHotel API v1"
        );
    });
}

app.UseHttpsRedirection(); // pipelines

// app.Use(async (context, next) =>
// {
//     Console.WriteLine("1. Request entering middleware");

//     await next();

//     Console.WriteLine("4. Response leaving middleware");
// });

// // Middleware A
// app.Use(async (context, next) =>
// {
//     Console.WriteLine("A - Before");

//     await next();

//     Console.WriteLine("A - After");
// });


// // Middleware B
// app.Use(async (context, next) =>
// {
//     Console.WriteLine("B - Before");

//     await next();

//     Console.WriteLine("B - After");
// });

// // Terminal Middleware C
// app.Run(async context =>
// {
//     Console.WriteLine("C - Terminal middleware executing");

//     context.Response.ContentType = "text/plain";

//     await context.Response.WriteAsync(
//         "Request handled by terminal middleware."
//     );
// });
// Middleware branch
// app.Map("/hotel-check", hotelBranch =>
// {
//     hotelBranch.Run(async context =>
//     {
//         Console.WriteLine("Hotel Check branch executing");

//         await context.Response.WriteAsync(
//             "Welcome to Hotel Check!"
//         );
//     });
// });

// #region minimal API
// var summaries = new[]
// {
//     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
// };

// app.MapGet("/weatherforecast", () =>
// {
//     var forecast =  Enumerable.Range(1, 5).Select(index =>
//         new WeatherForecast
//         (
//             DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//             Random.Shared.Next(-20, 55),
//             summaries[Random.Shared.Next(summaries.Length)]
//         ))
//         .ToArray();
//     return forecast;
// })
// .WithName("GetWeatherForecast");
// #endregion

// app.UseExceptionHandler(errorApp =>
// {
//     errorApp.Run(async context =>
//     {
//         context.Response.StatusCode = 500;
//         context.Response.ContentType = "application/json";

//         await context.Response.WriteAsJsonAsync(new
//         {
//             message = "An unexpected error occurred."
//         });
//     });
// });

app.MapControllers();
app.Run();


