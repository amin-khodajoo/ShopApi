using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Resend;
using SweetShop.Api.Middlewares;
using SweetShop.Api.Swagger;
using SweetShop.Application.Common.Settings;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Application.Services;
using SweetShop.Infrastructure;
using SweetShop.Infrastructure.Persistence;
using SweetShop.Infrastructure.Persistence.Seed;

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
// Infrastructure
//--------------------------------------
builder.Services.AddInfrastructure(builder.Configuration);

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
// Application Services
//--------------------------------------
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ITicketService, TicketService>();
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
        .GetRequiredService<SweetShopDbContext>();

    await DbSeeder.SeedAsync(context);
}

//--------------------------------------
// Middleware
//--------------------------------------
app.UseMiddleware<ExceptionHandlingMiddleware>();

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
