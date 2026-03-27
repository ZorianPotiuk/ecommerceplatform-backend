using ECommercePlatform.Api.Extensions;
using ECommercePlatform.Api.Middleware;
using ECommercePlatform.Core.Interfaces;
using ECommercePlatform.DbAccess;
using ECommercePlatform.DbAccess.Repositories;
using ECommercePlatform.Infrastructure.Services.Images;
using ECommercePlatform.Logic.Services.Products;
using ECommercePlatform.Logic.Services.Products.Books;
using ECommercePlatform.Logic.Services.Users;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers().AddCustomInvalidModelStateResponse();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<ECommerceStorePostgreDbContext>();

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<IProductPreparationService, ProductPreparationService>();

builder.Services.AddScoped<IBookRepository,BookRepository>();

builder.Services.AddScoped<IBookService,BookService>();

builder.Services.AddScoped<IProductImageStorageService, ProductImageStorageService>();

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

//app.UseAuthorization();

app.MapControllers();

app.Run();