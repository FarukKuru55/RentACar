using Microsoft.EntityFrameworkCore;
using RentACar.DataAccess.Concrete;
using RentACar.Business.Abstract;
using RentACar.Business.Concrete;

var builder = WebApplication.CreateBuilder(args);

// 1. MySQL Baðlantý Ayarý
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<RentACarContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. BAÐIMLILIK ENJEKSÝYONU (Dependency Injection) - EKSÝK OLAN KISIM BURASIYDI
// Sisteme diyoruz ki: "ICarService istenirse git CarManager'ý çalýþtýr."
builder.Services.AddScoped<ICarService, CarManager>();
builder.Services.AddScoped<IBrandService, BrandManager>();
builder.Services.AddScoped<IColorService, ColorManager>();
builder.Services.AddScoped<ICustomerService, CustomerManager>();
builder.Services.AddScoped<IRentalService, RentalManager>();
// 3. Controller desteði
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger ve Middleware ayarlarý
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();