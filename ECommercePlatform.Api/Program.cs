using ECommercePlatform.Api.Extensions;
using ECommercePlatform.Api.Middleware;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.Core.Interfaces.Auth;
using ECommercePlatform.Infrastructure;
using ECommercePlatform.DbAccess.DependencyInjection;
using ECommercePlatform.DbAccess.Repositories;
using ECommercePlatform.Infrastructure.Services.Images;
using ECommercePlatform.Infrastructure.Services.Jwt;
using ECommercePlatform.Infrastructure.Services.PasswordHasher;
using ECommercePlatform.Logic;
using ECommercePlatform.Logic.Auth;
using ECommercePlatform.Logic.BackgroundServices;
using ECommercePlatform.Logic.Services.Products;
using ECommercePlatform.Logic.Services.Products.Books;
using ECommercePlatform.Logic.Services.Users;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddCustomInvalidModelStateResponse();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddDbAccess(builder.Configuration);

builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

builder.Services.AddScoped<IJwtProvider ,JwtProvider>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<IProductPreparationService, ProductPreparationService>();

builder.Services.AddScoped<IBookRepository,BookRepository>();

builder.Services.AddScoped<IBookService,BookService>();

builder.Services.AddScoped<IProductReservationRepository,ProductReservationRepository>();

builder.Services.AddScoped<IProductImageStorageService, ProductImageStorageService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

builder.Services.AddScoped<IFailedOrderFinalizationsRepository, FailedOrderFinalizationsRepository>();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JwtOptions"));

builder.Services.AddApiAuthentication(builder.Configuration);

builder.Services.AddHostedService<ProductReservationCleanupBackgroundService>();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.ApplicationInjection();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseCors("FrontendPolicy");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();