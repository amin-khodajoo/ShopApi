using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Resend;
using ShopApi.Data;
using ShopApi.Interfaces;
using ShopApi.Repositories;
using ShopApi.Repositories.Interfaces;
using ShopApi.Services;
using ShopApi.Services.Interfaces;
using ShopApi.Settings;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;
var builder = WebApplication.CreateBuilder(args);

//--------------------------------------
// Controllers
//--------------------------------------
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

//--------------------------------------
// Swagger
//--------------------------------------
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT Access Token"
    });

    options.OperationFilter<AuthorizeCheckOperationFilter>();

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    options.IncludeXmlComments(xmlPath);
});

//--------------------------------------
// Database
//--------------------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

//--------------------------------------
// JWT Settings
//--------------------------------------
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection(JwtOptions.SectionName));

var jwt = builder.Configuration
    .GetSection(JwtOptions.SectionName)
    .Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT settings are missing.");

if (string.IsNullOrWhiteSpace(jwt.SecretKey) ||
    Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32)
{
    throw new InvalidOperationException(
        "JWT SecretKey must be at least 32 bytes.");
}

if (jwt.AccessTokenMinutes <= 0 || jwt.RefreshTokenDays <= 0)
{
    throw new InvalidOperationException(
        "JWT token expiration values must be greater than zero.");
}

//--------------------------------------
// Authentication
//--------------------------------------
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,

            ValidateAudience = true,
            ValidAudience = jwt.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.SecretKey)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
    });

//--------------------------------------
// Authorization
//--------------------------------------
builder.Services.AddAuthorization();

//--------------------------------------
// Product
//--------------------------------------
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddScoped<IProductService, ProductService>();

//--------------------------------------
// Category
//--------------------------------------
builder.Services.AddScoped<ICategoryRepo, CategoryRepo>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

//--------------------------------------
// User
//--------------------------------------
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IUserService, UserService>();

//--------------------------------------
// Order
//--------------------------------------
builder.Services.AddScoped<IOrderRepo, OrderRepo>();
builder.Services.AddScoped<IOrderService, OrderService>();

//--------------------------------------
// Order
//--------------------------------------
builder.Services.AddScoped<ITicketRepo, TicketRepo>();
builder.Services.AddScoped<ITicketService, TicketService>();

//--------------------------------------
// Auth
//--------------------------------------
builder.Services.AddScoped<IAuthRepo, AuthRepo>();
builder.Services.AddScoped<IAuthService, AuthService>();


//--------------------------------------
// Resend Settings
//--------------------------------------
var resendApiKey = builder.Configuration["Resend:ApiKey"];

if (string.IsNullOrWhiteSpace(resendApiKey))
{
    throw new InvalidOperationException(
        "Resend API Key is missing.");
}

builder.Services.Configure<ResendOptions>(
    builder.Configuration.GetSection("Resend"));

//--------------------------------------
// Resend Dependency Injection
//--------------------------------------
builder.Services.AddResend(options =>
{
    options.ApiToken = resendApiKey;
});

//--------------------------------------
// Rate Limiting
//--------------------------------------
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("password-reset", httpContext =>
    {
        var ip = httpContext.Connection.RemoteIpAddress?.ToString()
                 ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ip,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

//--------------------------------------
// Database Seeder
//--------------------------------------
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await DbSeeder.SeedAsync(context);
}

//--------------------------------------
// Middleware
//--------------------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();