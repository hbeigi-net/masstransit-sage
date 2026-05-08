using MassTransit;
using Microsoft.EntityFrameworkCore;
using Orders.Infrastructure.Persistence;
using Orders.Infrastructure.Saga;
using OrderSaga.Worker.StateMachine;
using Quartz;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<OrdersDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddQuartz();

builder.Services.AddMassTransit(x =>
{
	x.AddQuartzConsumers();

	x.SetEntityFrameworkSagaRepositoryProvider(r =>
	{
		r.ExistingDbContext<OrdersDbContext>();
		r.UseSqlServer();
	});

	x.AddSagaStateMachine<OrderStateMachine, OrderStateData>()
		.EntityFrameworkRepository(r =>
		{
			r.ExistingDbContext<OrdersDbContext>();
			r.ConcurrencyMode = ConcurrencyMode.Optimistic;
		});

	x.AddEntityFrameworkOutbox<OrdersDbContext>(o =>
	{
		o.UseSqlServer();
		o.UseBusOutbox();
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

			 cfg.UseMessageScheduler(new Uri("queue:quartz"));

			 cfg.ConfigureEndpoints(context);
		 });
});

var app = builder.Build();
await app.RunAsync();