using Spectre.Console.Cli;

namespace CrwDotNetMcpServer;

public sealed class Settings : CommandSettings
{
    [CommandOption("-u|--user-home", true)]
    public string UserHome { get; init; } = default!;

    [CommandOption("-l|--local-app-data")]
    public string? LocalAppData { get; init; }

    [CommandOption("-a|--app-data")]
    public string? AppData { get; init; }

    [CommandOption("-p|--program-files")]
    public string? ProgramFiles { get; init; }
}