using HuntDev.Worker;
using HuntDev.Application.Repositories;
using HuntDev.Infrastructure.Repositories;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton<IJobRepository, JobRepository>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();