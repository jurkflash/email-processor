using Amazon;
using Amazon.Runtime;
using Amazon.SimpleEmail;
using Microsoft.Extensions.Options;
using Pokok.BuildingBlocks.Messaging.RabbitMQ;
using Pokok.EmailProcessor.Application.Interfaces;
using Pokok.EmailProcessor.Application.Services;
using Pokok.EmailProcessor.Infrastructure.Configurations;
using Pokok.EmailProcessor.Infrastructure.Email;
using Pokok.EmailProcessor.Infrastructure.Messaging;
using Pokok.Messaging.Email;

var builder = Host.CreateApplicationBuilder(args);

// Application
builder.Services.AddSingleton<EmailMessageHandler>();
builder.Services.AddSingleton<IEmailSender, SesEmailSender>();

builder.Services.AddSingleton<IRabbitMQMessageHandler<EmailDispatchMessage>, EmailMessageHandlerAdapter>();
builder.Services.AddSingleton<IRabbitMQConnection, RabbitMQConnection>();
builder.Services.Configure<RabbitMQOptions>(builder.Configuration.GetSection("RabbitMQ"));

builder.Services.Configure<AwsSesOptions>(
    builder.Configuration.GetSection(AwsSesOptions.SectionName));

builder.Services.AddSingleton<IAmazonSimpleEmailService>(sp =>
{
    var options = sp.GetRequiredService<IOptions<AwsSesOptions>>().Value;

    var credentials = new BasicAWSCredentials(options.AccessKey, options.SecretKey);
    var config = new AmazonSimpleEmailServiceConfig
    {
        RegionEndpoint = RegionEndpoint.GetBySystemName(options.Region)
    };

    return new AmazonSimpleEmailServiceClient(credentials, config);
});

builder.Services.AddHostedService(provider =>
{
    var connection = provider.GetRequiredService<IRabbitMQConnection>();
    var handler = provider.GetRequiredService<IRabbitMQMessageHandler<EmailDispatchMessage>>();
    var logger = provider.GetRequiredService<ILogger<RabbitMQMessageConsumer<EmailDispatchMessage>>>();
    return new RabbitMQMessageConsumer<EmailDispatchMessage>(connection, handler, logger, "email-messages", "Email");
});

var host = builder.Build();
await host.RunAsync();
