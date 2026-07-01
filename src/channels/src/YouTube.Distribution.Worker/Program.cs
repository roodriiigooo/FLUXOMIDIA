using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Persistence.Postgres; 
using YouTube.Distribution.Worker.Adapter;
using YouTube.Distribution.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();
builder.Services.AddScoped<YouTubeAdapter>();

// Refatorado: Uma única linha para configurar toda a persistência.
builder.Services.AddPostgresPersistence(builder.Configuration);

// Configuração do MassTransit
builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.AddConsumer<DistributeVideoConsumer>();

    busConfigurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["MessageBroker:Host"], "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(context);
        cfg.UseMessageRetry(r =>
        {
            r.Interval(5, TimeSpan.FromMilliseconds(500));
            r.Handle<DbUpdateConcurrencyException>();
        });
    });
});

var host = builder.Build();
host.Run();