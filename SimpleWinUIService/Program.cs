using SimpleWinUIService;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "SimpleWinUIService";
});
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
