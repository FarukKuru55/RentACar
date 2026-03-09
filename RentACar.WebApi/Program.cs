using Microsoft.EntityFrameworkCore;
using RentACar.DataAccess.Concrete;
using RentACar.Business.Abstract;
using RentACar.Business.Concrete;
using RentACar.DataAccess.Abstract;
using RentACar.DataAccess.Concrete.EntityFramework;
using RentACar.Business.MappingProfiles; 
using RentACar.WebApi.Middleware;
using AutoMapper;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný Baðlantýsý (Güvenli Alan: Þifreler appsettings.json'da)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<RentACarContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. Business Layer Kayýtlarý (Manager'lar)
builder.Services.AddScoped<ICarService, CarManager>();
builder.Services.AddScoped<IBrandService, BrandManager>();
builder.Services.AddScoped<IColorService, ColorManager>();
builder.Services.AddScoped<ICustomerService, CustomerManager>();
builder.Services.AddScoped<IRentalService, RentalManager>();

// 3. Data Access Layer Kayýtlarý (DAL'lar)
builder.Services.AddScoped<ICarDal, EfCarDal>();
builder.Services.AddScoped<IBrandDal, EfBrandDal>();
builder.Services.AddScoped<IColorDal, EfColorDal>();
builder.Services.AddScoped<ICustomerDal, EfCustomerDal>();
builder.Services.AddScoped<IRentalDal, EfRentalDal>();

// 4. Profesyonel Araçlar
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 5. Global Hata Bekçisi (Middleware) Try-catch yazmamýzý gerek kalmadý
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();