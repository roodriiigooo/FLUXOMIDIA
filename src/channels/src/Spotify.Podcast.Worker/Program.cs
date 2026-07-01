using MassTransit;
using Microsoft.EntityFrameworkCore;
using ProcessingJob.Application.Ports.Driven;
using Shared.Infrastructure.Persistence.Postgres;
using Shared.Infrastructure.Persistence.Postgres.Repositories;
using Spotify.Podcast.Worker.Adapter;
using Spotify.Podcast.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);

// 1. Adiciona os serviços essenciais
builder.Services.AddLogging();
builder.Services.AddScoped<SpotifyAdapter>(); // Registra o Adapter específico deste canal

// 2. Configuração da Persistência
// Chama nosso método de extensão centralizado para configurar o DbContext e todos os repositórios
builder.Services.AddPostgresPersistence(builder.Configuration);

// 3. Configuração do MassTransit
builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.AddConsumer<DistributeAudioConsumer>();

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