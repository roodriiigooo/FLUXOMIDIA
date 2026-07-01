using MassTransit;
using Transcoding.Audio.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddLogging();

builder.Services.AddMassTransit(busConfigurator =>
{
    busConfigurator.AddConsumer<ProcessAudioConsumer>();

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