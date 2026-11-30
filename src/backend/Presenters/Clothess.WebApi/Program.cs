using Clothess.Persistense;
using Clothess.Persistense.EntityFramework;
using Clothess.UseCases;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddPersistense(
    new()
    {
        ConnectionString =
            builder.Configuration.GetConnectionString("Default")
            ?? throw new ArgumentNullException("Не указана строка подключения"),
    }
);
builder.Services.AddUseCases();
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "Angular",
        policy =>
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
    );
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
}

app.UseCors("Angular");
app.MapControllers();

app.Run();
