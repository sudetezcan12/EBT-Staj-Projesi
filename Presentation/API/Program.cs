using Application.Abstuct;
using Application.Abstuct.Servises;
using Infrastcture.Persistence;
using Infrastructure.Persistence.Servises;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Persistence.Repository;
using Persistence.Servises;
using API.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// 1. Controller ve API Explorer servislerini ekleyin
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactIzin", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // React'in çalıştığı adres
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITahsisatRepository , TahsisatRepository>();
builder.Services.AddScoped<ITahsisatServis, TahsisatServis>();
builder.Services.AddScoped<IBasvurularRepository,  BasvurularReposity>();
builder.Services.AddScoped<INoktalarRepository, NoktalarRepository>();
builder.Services.AddScoped<IBasvurularServis, BasvurularServis>();
builder.Services.AddScoped<INoktalarServis, NoktalarServis>();
builder.Services.AddScoped<IUserServis, UserServis>();
builder.Services.AddSingleton<SessionStore>();

// 2. Swagger oluşturucu servisini ekleyin
builder.Services.AddSwaggerGen();

// Veritabanı bağlantısını servislere ekliyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "My API v1");
        // Swagger UI'ı uygulamanın ana dizininde açmak isterseniz:
        // options.RoutePrefix = string.Empty; 
    });

}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("ReactIzin");
app.UseAuthorization();



app.MapControllers();

app.Run();
