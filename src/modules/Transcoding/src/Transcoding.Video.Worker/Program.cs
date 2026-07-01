using MassTransit;
using Transcoding.Video.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();

// Configuração do MassTransit (simples, sem banco de dados)
builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.AddConsumer<TranscodeVideoConsumer>();

    busConfigurator.UsingRabbitMq((context, cfg) =>
    {
        // Alterado para ler a configuração do appsettings.json
        cfg.Host(builder.Configuration["MessageBroker:Host"], "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();