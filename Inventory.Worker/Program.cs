using Inventory.Worker.Consumers;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Orders.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<OrdersDbContext>(options =>
{
  options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddMassTransit(x =>
{
  x.AddConsumers(typeof(ReleaseInventoryConsumer).Assembly);


  x.AddEntityFrameworkOutbox<OrdersDbContext>(o =>
  {
    o.UseSqlServer();
    o.DisableInboxCleanupService();
  });

  x.AddConfigureEndpointsCallback((context, _, cfg) =>
  {
    cfg.UseEntityFrameworkOutbox<OrdersDbContext>(context);
  });


  x.UsingRabbitMq((context, cfg) =>
     {
       var rabbitMqSettings = builder
          .Configuration
          .GetSection("RabbitMQ");

       var host = rabbitMqSettings.GetValue<string>("Host");
       var virtualHost = rabbitMqSettings.GetValue<string>("VirtualHost");
       var port = rabbitMqSettings.GetValue<int>("Port");
       var username = rabbitMqSettings.GetValue<string>("Username");
       var password = rabbitMqSettings.GetValue<string>("Password");

       cfg.Host(host, (ushort)port, virtualHost, h =>
      {
        h.Username(username!);
        h.Password(password!);
      });

       cfg.ConfigureEndpoints(context);
     });

});


var host = builder.Build();
await host.RunAsync();
