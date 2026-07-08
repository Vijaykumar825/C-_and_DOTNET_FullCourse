using ConsoleLogService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Console Log Service";
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

