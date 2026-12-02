using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using WarehouseInventory.API.Data;
using WarehouseInventory.API.Data.Seeders;
using WarehouseInventory.API.DTOs;
using WarehouseInventory.API.Models;
using WarehouseInventory.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1. Register Authentication with JwtBearer

//builder.Services.AddAuthentication(options =>
//{
//    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//    options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
//}).

var key = builder.Configuration["JwtStrings:Key"] ?? throw new InvalidOperationException("JWT key is not configured.");
var keyBytes = Convert.FromBase64String(key);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JwtStrings:Issuer"],

        ValidateAudience = true,
        ValidAudience = builder.Configuration["JwtStrings:Audience"],

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

        ValidateLifetime = true,
        // Optional: Remove the default 5-minute grace period after expiration
        ClockSkew = TimeSpan.Zero

    };
});
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IAuthService, AuthService>();


builder.Services.AddAutoMapper(o=>
{
    o.CreateMap<Category,CategoryDTO>().ReverseMap();

    o.CreateMap<ProductDTO, Product>();
    o.CreateMap<Product, ProductDTO>().
    ForMember(dest => dest.CategoryName,
    opt => opt.MapFrom(src => src.Category.Name));
   
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


var app = builder.Build();

//Apply database migrations
await ApplyDatabaseMigrationsAsync(app);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    await using var scope = app.Services.CreateAsyncScope();
    await AdminSeeder.SeedAdminAsync(scope.ServiceProvider,app.Configuration);
    
}

app.UseHttpsRedirection();
// 2. Add Middleware in the exact order below (Authentication MUST come before Authorization)

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task ApplyDatabaseMigrationsAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();
    await dbContext.Database.MigrateAsync();
}