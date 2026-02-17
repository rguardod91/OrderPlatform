using Microsoft.EntityFrameworkCore;
using OrderPlatform.Persistence;
using OrderPlatform.BackgroundWorkers.BackgroundWorkers.Services;
using OrderPlatform.BackgroundWorkers.BackgroundWorkers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton(new RabbitMqPublisher("rabbitmq"));

builder.Services.AddHostedService<OutboxProcessorWorker>();

var host = builder.Build();
host.Run();
