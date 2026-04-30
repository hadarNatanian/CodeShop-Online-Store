using Dal.Models;
using Microsoft.EntityFrameworkCore;
using IDal;
using IBll;
using Dal;
using Bll;

var builder = WebApplication.CreateBuilder(args);

// ------------------------
// 1️⃣ רישום DbContext
// ------------------------
builder.Services.AddDbContext<CodeShopDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ------------------------
// 2️⃣ רישום DAL
// ------------------------
builder.Services.AddScoped<IProductDal, ProductDal>();
builder.Services.AddScoped<ICustomerDal, CustomerDal>();
builder.Services.AddScoped<IPurchaseDal, PurchaseDal>();
builder.Services.AddScoped<IPurchaseDetailsDal, PurchaseDetailsDal>();

// ------------------------
// 3️⃣ רישום BLL
// ------------------------
builder.Services.AddScoped<IProductBll, ProductBll>();
builder.Services.AddScoped<ICustomerBll, CustomerBll>();
builder.Services.AddScoped<IPurchaseBll, PurchaseBll>();
builder.Services.AddScoped<IPurchaseDetailsBll, PurchaseDetailsBll>();

// ------------------------
// 4️⃣ Controllers + Swagger
// ------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ------------------------
// 5️⃣ CORS – מאפשר Angular
// ------------------------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// ------------------------
// 6️⃣ בניית האפליקציה
// ------------------------
var app = builder.Build();

// Swagger במידה והסביבה היא Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// הפניות HTTPS
app.UseHttpsRedirection();
app.UseStaticFiles();

// הפעלת CORS
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
