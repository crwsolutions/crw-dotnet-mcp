using Spectre.Console.Cli;
using System.ComponentModel;

namespace CrwDotNetMcpServer;

public sealed class Settings : CommandSettings
{
    [CommandOption("-u|--user-home", true)]
    [Description(@"eg c:\users\<username>")]
    public string UserHome { get; init; } = default!;

    [CommandOption("-l|--local-app-data")]
    [Description(@"Default: <user-home> + \AppData\Local")]
    public string? LocalAppData { get; init; }

    [CommandOption("-a|--app-data")]
    [Description(@"Default: <user-home> + \AppData\Roaming")]
    public string? AppData { get; init; }

    [CommandOption("-p|--program-files")]
    [DefaultValue("C:\\Program Files")]
    public string? ProgramFiles { get; init; }
}