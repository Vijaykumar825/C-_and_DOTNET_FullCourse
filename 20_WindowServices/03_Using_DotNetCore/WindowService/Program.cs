using WindowService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Folder Cleaner Service";
});
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();

