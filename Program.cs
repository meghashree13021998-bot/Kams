/*using Microsoft.EntityFrameworkCore;
using panchayath.DAL;
using panchayath.Model;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MyAppDBContext>(options => options.UseSqlServer
(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers().AddNewtonsoftJson(); 
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

var app = builder.Build();

    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();



*/

/*using Microsoft.EntityFrameworkCore;
using panchayath.DAL;
using panchayath.Model;

var builder = WebApplication.CreateBuilder(args);

// Configure database context
builder.Services.AddDbContext<MyAppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Newtonsoft JSON support
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod();
    });
});

// Disable the Server header in Kestrel
builder.WebHost.ConfigureKestrel(options =>
{
    options.AddServerHeader = false; // Disable Server header from Kestrel
});

var app = builder.Build();

// Serve static files and disable ETag for them
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Remove("ETag");
    }
});

// Middleware to remove Server and ETag headers for all responses
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        // Remove specific headers
        context.Response.Headers.Remove("Server");
        context.Response.Headers.Remove("X-Powered-By");
        context.Response.Headers.Remove("ETag");
        return Task.CompletedTask;
    });
    await next();
});

// Enable Swagger and Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Apply CORS policies
app.UseCors();
app.UseHttpsRedirection();

// Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Run the application
app.Run();*/


/*using Microsoft.EntityFrameworkCore;
using panchayath.DAL;
using panchayath.Model;

var builder = WebApplication.CreateBuilder(args);

// Configure database context
builder.Services.AddDbContext<MyAppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Newtonsoft JSON support
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod();
    });
});

// Configure HTTP.sys
builder.WebHost.UseHttpSys(options =>
{
    // No explicit option exists to remove Server header in HTTP.sys
    // Ensure it is removed using middleware or other methods below
});

var app = builder.Build();

// Serve static files and disable ETag for them
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.Remove("ETag");
    }
});

// Middleware to remove Server and ETag headers for all responses
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        // Remove specific headers
        context.Response.Headers.Remove("Server");
        context.Response.Headers.Remove("X-Powered-By");
        context.Response.Headers.Remove("ETag");
        return Task.CompletedTask;
    });
    await next();
});

// Enable Swagger and Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Apply CORS policies
app.UseCors();
app.UseHttpsRedirection();

// Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Run the application
app.Run();
*/


using Kamsproject.Filter;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using panchayath.DAL;
using panchayath.Model;

var builder = WebApplication.CreateBuilder(args);

// Configure database context
builder.Services.AddDbContext<MyAppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register CodeGeneratorService
builder.Services.AddScoped<CodeGeneratorService>();


// Add Newtonsoft JSON support
builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policyBuilder =>
    {
        policyBuilder.AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod();
    });
});

// Add IIS Integration
builder.WebHost.UseIISIntegration();

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers.Remove("Server");
        context.Response.Headers.Remove("X-Powered-By");
        context.Response.Headers.Remove("ETag");
        return Task.CompletedTask;
    });
    await next();
});

// Enable Swagger and Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// Apply CORS policies
app.UseCors();
app.UseHttpsRedirection();

// Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Run the application
app.Run();

