using Microsoft.OpenApi.Models;
using System.Reflection;

// Create a builder for the web application
var builder = WebApplication.CreateBuilder(args);


// -----------------------------
// STEP 1: Add Controllers
// -----------------------------
// This enables controller-based API (RobotCommandsController, MapsController)
builder.Services.AddControllers();


// -----------------------------
// STEP 2: Add Swagger (API Documentation)
// -----------------------------
// Swagger helps to see and test API in browser
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Basic information shown in Swagger UI
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Robot Controller API",     // API name
        Version = "v1",                     // Version
        Description = "API for managing robot commands and maps",
        Contact = new OpenApiContact
        {
            Name = "umeda",
            Email = "put a university email",
        }
    });

    // This connects XML comments (///) to Swagger
    // So your comments appear in Swagger UI
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});


// Build the application
var app = builder.Build();


// -----------------------------
// STEP 3: Enable Swagger UI
// -----------------------------
// This allows you to open Swagger in browser
// Example: http://localhost:xxxx/swagger
app.UseSwagger();


// -----------------------------
// STEP 4: Enable Static Files
// -----------------------------
// Needed for custom CSS and images (logo)
app.UseStaticFiles();


// -----------------------------
// STEP 5: Customize Swagger UI
// -----------------------------
// Inject custom CSS file (theme + logo)
app.UseSwaggerUI(setup =>
{
    
    // Correct path 
    setup.InjectStylesheet("/styles/theme-feeling-blue.css");
});


// -----------------------------
// STEP 6: Map Controllers
// -----------------------------
// This activates your API endpoints
// Example:
// /api/robot-commands
// /api/maps
app.MapControllers();


// -----------------------------
// STEP 7: Run Application
// -----------------------------
app.Run();