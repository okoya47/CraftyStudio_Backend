using API_CRAFTISTIC.DBContext;
using API_CRAFTISTIC.Helpers;
using API_CRAFTISTIC.Models;
using API_CRAFTISTIC.Repositories;
using API_CRAFTISTIC.UtilityService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MpesaAPI.Model;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API_CRAFTISTIC", Version = "v1" });
    c.OperationFilter<SwaggerFileUploadOperation>(); // Enable file upload
});

builder.Services.AddDbContext<craftisticDB>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("craftConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null
        )
    );
});

// Repositories and services
builder.Services.AddTransient<IUserRepository, UsersRepository>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<ICategoryRepository, CategoryRepository>();
builder.Services.AddTransient<ICartRepository, CartRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddHttpClient();

// File upload size
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50MB
});

// Load mpesaConfig.json
builder.Configuration.AddJsonFile("DarajaSettings.json", optional: false, reloadOnChange: true);

// Register services
builder.Services.Configure<DarajaSettings>(builder.Configuration.GetSection("DarajaSettings"));

// Register IHttpClientFactory
builder.Services.AddHttpClient();

// Register your DarajaService
builder.Services.AddScoped<DarajaService>();

// ✅ CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("myPolicy", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowAnyOrigin();
             // .WithOrigins("http://craftystudios.runasp.net", "https://craftystudios.runasp.net", "http://localhost:4200", "https://localhost:4200");

    });
});

// Authentication
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("secret_bdaksbasbaksbajsbaa_asansasnalsnaksna")),
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<craftisticDB>();
    await db.Database.MigrateAsync(); // or .Migrate() if sync

    if (!db.users.Any(u => u.username == "admin"))
    {
        var hasher = new PasswordHasher<string>();
        var admin = new Users
        {
            username = "admin",
            fullname = "System Administrator",
            email = "antony.okoya047@gmail.com",
            token = "",
            role = "admin",
            password = passwordHasher.HashPassword("Admin@123"),
            refreshToken = "",
            refreshTokenExpiryTime = DateTime.UtcNow.AddDays(7),
            resetPasswordToken = null,
            IsEmailVerified = true,
        };

        db.users.Add(admin);
        await db.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();            // ✅ Required for CORS
app.UseCors("myPolicy");     // ✅ Must be after UseRouting

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Swagger file upload customization
public class SwaggerFileUploadOperation : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var fileUploadMime = "multipart/form-data";
        if (operation.OperationId == "CreateProduct" || operation.OperationId == "UpdateProduct")
        {
            operation.Parameters.Clear();
            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    [fileUploadMime] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties =
                            {
                                ["imageFile"] = new OpenApiSchema { Type = "string", Format = "binary" },
                            }
                        }
                    }
                }
            };
        }
    }
}
