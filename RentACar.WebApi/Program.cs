using Microsoft.EntityFrameworkCore;
using RentACar.DataAccess.Concrete;
using RentACar.Business.Abstract;
using RentACar.Business.Concrete;
using RentACar.DataAccess.Abstract;
using RentACar.DataAccess.Concrete.EntityFramework;



var builder = WebApplication.CreateBuilder(args);

// 1. MySQL Baðlantý Ayarý
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<RentACarContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// --- SERVICES ---
builder.Services.AddScoped<ICarService, CarManager>();
builder.Services.AddScoped<IBrandService, BrandManager>();
builder.Services.AddScoped<IColorService, ColorManager>();
builder.Services.AddScoped<ICustomerService, CustomerManager>();
builder.Services.AddScoped<IRentalService, RentalManager>();

// --- DATA ACCESS (BUNLAR EKSÝK!) ---
builder.Services.AddScoped<ICarDal, EfCarDal>();
builder.Services.AddScoped<IBrandDal, EfBrandDal>();
builder.Services.AddScoped<IColorDal, EfColorDal>();
builder.Services.AddScoped<ICustomerDal, EfCustomerDal>();
builder.Services.AddScoped<IRentalDal, EfRentalDal>();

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