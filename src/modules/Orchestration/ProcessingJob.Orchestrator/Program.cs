using MassTransit;
using Microsoft.EntityFrameworkCore;
using ProcessingJob.Application.Ports.Driven;
using ProcessingJob.Orchestrator.Consumers;
using Shared.Infrastructure.Persistence.Postgres;
using Shared.Infrastructure.Persistence.Postgres.Repositories;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();

// Garante que o serviço de persistência está registrado
builder.Services.AddPostgresPersistence(builder.Configuration);

// Configuração do MassTransit
builder.Services.AddMassTransit(busConfigurator =>
{
    // A LINHA MAIS IMPORTANTE: Registra os consumidores que este worker hospeda.
    // Sem isso, ele não se inscreve para receber nenhuma mensagem.
    busConfigurator.AddConsumer<JobOrchestratorConsumer>();
    busConfigurator.AddConsumer<JobFaultConsumer>();

    busConfigurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["MessageBroker:Host"], "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        // Este comando lê os consumidores registrados e cria as filas e bindings necessários.
        cfg.ConfigureEndpoints(context);

        // Adiciona a política de retentativa para o caso de falha no banco
        cfg.UseMessageRetry(r =>
        {
            r.Interval(5, TimeSpan.FromMilliseconds(200));
            r.Handle<DbUpdateConcurrencyException>();
        });
    });
});

var host = builder.Build();
host.Run();