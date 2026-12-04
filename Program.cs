using MedicalApiClean.Services;
using MedicalApiClean.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Подключение к базе данных SQLite
builder.Services.AddDbContext<MedicalDbContext>(options =>
    options.UseSqlite("Data Source=medical.db"));


builder.Services.AddControllers();
builder.Services.AddSingleton<IGosReestr, FakeGosReestr>(); // У вас уже есть
builder.Services.AddControllers();
builder.Services.AddSingleton<IGosReestr, FakeGosReestr>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.Run();