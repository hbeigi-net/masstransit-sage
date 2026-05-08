using MassTransit;
using Microsoft.EntityFrameworkCore;
using Orders.Application.Interfaces;
using Orders.Infrastructure.Persistence;
using Orders.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddDbContext<OrdersDbContext>(x =>
{
    var connectionString = builder
        .Configuration
        .GetSection("ConnectionStrings")
        .GetValue<string>("DefaultConnection");

    x.UseSqlServer(connectionString);
});


builder.Services.AddMassTransit(x =>
{
    x.AddEntityFrameworkOutbox<OrdersDbContext>(o =>
    {
        o.UseSqlServer();
        o.UseBusOutbox();
        o.DisableInboxCleanupService();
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


builder.Services.AddControllers();

var app = builder.Build();
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
