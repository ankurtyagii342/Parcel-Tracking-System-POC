using BuildingBlocks;
using ParcelTracking.Domain.Interfaces;
using ParcelTracking.Infrastructure.Messaging;
using ParcelTracking.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Repository
builder.Services.AddSingleton<IParcelRepository, InMemoryParcelRepository>();

// Event Publisher
builder.Services.AddSingleton<IEventPublisher, QueuePublisher>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();