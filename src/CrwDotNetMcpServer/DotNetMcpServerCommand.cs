using CrwDotNetMcpServer.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Spectre.Console.Cli;

namespace CrwDotNetMcpServer;

public sealed class DotNetMcpServerCommand : Command<Settings>
{
    public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        return ExecuteAsync(settings).GetAwaiter().GetResult();
    }

    private static async Task<int> ExecuteAsync(Settings settings)
    {
        var builder = Host.CreateApplicationBuilder();

        // Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
        builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

        // Add the MCP services: the transport to use (stdio) and the tools to register.
        builder.Services
            .AddSingleton(settings)
            .AddMcpServer()
            .WithStdioServerTransport()
            .WithTools(new DotnetTools(settings));

        await builder.Build().RunAsync();

        return 0;
    }
}
