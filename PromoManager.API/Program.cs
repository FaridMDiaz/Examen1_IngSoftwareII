using PromoManager.Application.Interfaces;
using PromoManager.Application.Services;
using PromoManager.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ICouponReadRepository, InMemoryCouponRepository>();
builder.Services.AddSingleton<ICouponWriteRepository, InMemoryCouponRepository>();
builder.Services.AddSingleton<CouponAppService>();

var app = builder.Build();
app.MapControllers();
app.Run();
