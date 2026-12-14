using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MonfernoRingItems.DataContext;
using MonfernoRingItems.Entities;
using MonfernoRingItems.Services.Authentication;
using OpenIddict.Abstractions;
using System.Reflection;
using static OpenIddict.Abstractions.OpenIddictConstants;
//using MonfernoRingItems.Services.OLD.FoodService;
//using MonfernoRingItems.Services.OLD;
using FluentValidation;
using MonfernoRingItems.Common.Behaviors;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("MonfernoDbConnection"));
});

builder.Services.AddMediatR(cfg =>
{
    // Mencari seluruh Handler dalam project
    cfg.RegisterServicesFromAssembly(
        Assembly.GetExecutingAssembly());

    // Memasang Validation Pipeline
    cfg.AddOpenBehavior(
        typeof(ValidationBehavior<,>));
});

// Mendaftarkan seluruh FluentValidation Validator
builder.Services.AddValidatorsFromAssembly(
    Assembly.GetExecutingAssembly());

builder.Services
    .AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddOpenIddict()
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
               .UseDbContext<AppDbContext>()
               .ReplaceDefaultEntities<Guid>();
    })
    .AddServer(options =>
    {
        // Authorization endpoint
        options.SetAuthorizationEndpointUris("/connect/authorize");

        // Token endpoint
        options.SetTokenEndpointUris("/connect/token");

        // Enable Authorization Code Flow
        options.AllowAuthorizationCodeFlow();

        // Require PKCE
        options.RequireProofKeyForCodeExchange();

        // Register signing and encryption certificates
        options.AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate();

        // Register ASP.NET Core host
        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableTokenEndpointPassthrough();

        options.RegisterScopes(
            Scopes.OpenId,
            Scopes.Profile,
            Scopes.Email
        );
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost3000",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

//builder.Services.AddScoped<CompanyService>();
//builder.Services.AddScoped<FoodService>();
//builder.Services.AddScoped<CompanyEmployeeService>();
//builder.Services.AddScoped<FoodIngredientUsageService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<OpenIddictSeeder>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider
        .GetRequiredService<OpenIddictSeeder>();

    await seeder.SeedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseCors("AllowLocalhost3000");


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
