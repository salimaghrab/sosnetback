using SOS_main.Auth;
using SOS_main.Infrastructure.ServiceImpl;
using SOS_main.Models.Buisness;
using SOS_main.Models.Business;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using SOS_main.Models.IDAO;
using System.Text;
using SOS_main.Models.Domaine;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IUserDAO, UserServiceImpl>();
builder.Services.AddScoped<GereUser>();
builder.Services.AddScoped<IEmployeeDAO, EmployeeServiceImpl>();
builder.Services.AddScoped<GereEmployee>();
builder.Services.AddScoped<IClientDAO, ClientServiceImpl>();
builder.Services.AddScoped<GereClient>();
builder.Services.AddScoped<IDepartmentDAO, DepartmentServiceImpl>();
builder.Services.AddScoped<GereDepartment>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IEquipmentModelDAO, EquipmentModelServiceImpl>();
builder.Services.AddScoped<GereEquipmentModel>();
builder.Services.AddScoped<ISiteDAO, SiteServiceImpl>();
builder.Services.AddScoped<IContractDAO, ContractServiceImpl>();
builder.Services.AddScoped<IMaintenanceDAO, MaintenanceServiceImpl>();
builder.Services.AddScoped<IEquipmentDAO, EquipmentServiceImpl>();

builder.Services.AddScoped<IEngineerDAO, EngineerServiceImpl>();
builder.Services.AddScoped<IBrandDAO, BrandServiceImpl>();
builder.Services.AddScoped<IServiceTypeDAO, ServiceTypeServiceImpl>();
builder.Services.AddScoped<IMaintenanceTypeDAO, MaintenanceTypeServiceImpl>();
builder.Services.AddScoped<IEquipmentModelDAO, EquipmentModelServiceImpl>();
builder.Services.AddScoped<IContractServiceDAO, ContractServiceServiceImpl>();
builder.Services.AddScoped<GereContract>();
// Register TokenService
builder.Services.AddScoped<TokenService>();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
var key = Encoding.ASCII.GetBytes(jwtSettings.Key);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
          .SetIsOriginAllowed(origin =>
          {
              if (string.IsNullOrEmpty(origin)) return false;
              try
              {
                  var h = new Uri(origin).Host.ToLowerInvariant();
                  return h.EndsWith(".vercel.app") || h.EndsWith(".ngrok-free.app") || h.EndsWith(".ngrok.app");
              }
              catch { return false; }
          })
          .AllowAnyHeader()
          .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 1) IMPORTANT: routing before CORS when using endpoint routing
app.UseRouting();

// 2) CORS policy (must be before Authentication/Authorization)
app.UseCors("AllowFrontend");

// 3) Optional debug logging + temporary OPTIONS fallback (safe for testing)
app.Use(async (context, next) =>
{
    var origin = context.Request.Headers["Origin"].ToString();
    Console.WriteLine($"[DEBUG CORS] {DateTime.UtcNow:O} {context.Request.Method} {context.Request.Path} Origin={origin} StatusCodeBefore={context.Response.StatusCode}");

    if (string.Equals(context.Request.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
    {
        // Echo origin (only for debug) — do not use this in production long-term
        if (!string.IsNullOrEmpty(origin))
        {
            context.Response.Headers["Access-Control-Allow-Origin"] = origin;
        }
        else
        {
            context.Response.Headers["Access-Control-Allow-Origin"] = "*";
        }
        context.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE, OPTIONS";
        context.Response.Headers["Access-Control-Allow-Headers"] = "Authorization, Content-Type, X-Requested-With";
        context.Response.Headers["Access-Control-Max-Age"] = "86400";
        context.Response.Headers["Access-Control-Allow-Credentials"] = "true";
        context.Response.StatusCode = 200;
        await context.Response.CompleteAsync();
        Console.WriteLine("[DEBUG CORS] Returned forced preflight response.");
        return;
    }

    await next();
});

// 4) Authentication/Authorization
app.UseAuthentication();
app.UseAuthorization();

// 5) Map controllers
app.MapControllers();

app.Run();
