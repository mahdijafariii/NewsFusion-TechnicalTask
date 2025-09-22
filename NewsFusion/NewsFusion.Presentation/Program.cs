using Microsoft.EntityFrameworkCore;
using NewsFusion.Application.Interfaces.Cache;
using NewsFusion.CrossCutting.Cache;
using NewsFusion.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<NewsFusionDbContext>(options =>
    options.UseSqlite("Data Source=newsfusion.db"));
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<ICacheService, MemoryCacheService>();
var app = builder.Build();
app.UseHttpsRedirection();

app.Run();

