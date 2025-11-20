using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VinoModel.Context;
using VinoModel.Seed;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("Database") ??
    throw new Exception("Connection string is missing");

builder.Services.AddDbContext<VinoContext>(opt =>
    opt.UseNpgsql(connectionString));


builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<VinoContext>();
    await ctx.Database.MigrateAsync();
    await SeedService.Seed(ctx);
}

app.Run();

