using Asp.Versioning;
using System.Security.Claims;
using System.Text;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Quartz;
using WebAPI.Jobs;
using WebAPI.Middlewares;
using WebAPI.Services;
using WebAPI.Swagger;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Configure Jwt:Key using user secrets or an environment variable.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer is not configured.");
var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience is not configured.");
var jwtExpireMinutes = builder.Configuration.GetValue<int?>("Jwt:ExpireMinutes")
    ?? throw new InvalidOperationException("Jwt:ExpireMinutes is not configured.");
if (jwtExpireMinutes <= 0)
{
    throw new InvalidOperationException("Jwt:ExpireMinutes must be greater than zero.");
}
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
if (signingKey.KeySize < 256)
{
    throw new InvalidOperationException("Jwt:Key must be at least 256 bits.");
}

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header
    });
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MiniSomon API",
        Version = "v1"
    });

    options.SwaggerDoc("v2", new OpenApiInfo
    {
        Title = "MiniSomon API",
        Version = "v2"
    });

    options.OperationFilter<AuthorizeOperationFilter>();
});
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(
            builder.Configuration["Frontend:BaseUrl"]!)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
    });
});

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddMemoryCache();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity ҲАТМАН пеш аз AddAuthentication
builder.Services.AddIdentity<User, IdentityRole<int>>(options =>
    {
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IAdRepository, AdRepository>();
builder.Services.AddScoped<IAdService, AdService>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();

var tajikTime = TimeZoneInfo.FindSystemTimeZoneById("Asia/Dushanbe");

builder.Services.AddQuartz(q =>
{
    var jobKey = new JobKey(nameof(ReminderEmailJob));

    q.AddJob<ReminderEmailJob>(opts => opts.WithIdentity(jobKey));

    // Trigger 1: ҳар рӯз соати 16:09
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("reminder-1609-trigger")
        .UsingJobData("Subject", "Ёдраскунӣ аз MiniSomon")
        .UsingJobData("Message", "<p>Салом! Дар MiniSomon эълонҳои нав интизори шумост.</p>")
        // second minute hour day-of-month month day-of-week
        .WithCronSchedule("0 48 14 * * ?", x => x.InTimeZone(tajikTime)));

    // Trigger 2: ҳар рӯз соати 08:00
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("reminder-0800-trigger")
        .UsingJobData("Subject", "Субҳ бахайр!")
        .UsingJobData("Message", "<p>Субҳ бахайр! Рӯзатон хуш гузарад.</p>")
        .WithCronSchedule("0 0 8 * * ?", x => x.InTimeZone(tajikTime)));
});

builder.Services.AddQuartzHostedService(options =>
{
    options.WaitForJobsToComplete = true;
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MiniSomon API v1");
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "MiniSomon API v2");
    });
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseRouting();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
    await IdentitySeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
}

app.Run();