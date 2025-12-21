using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;

namespace CrwDotNetMcpServer.Tools;

public record ToolResponse(string Output);

public partial class DotnetTools
{
    [Dependency]
    private readonly Settings _settings;

    [McpServerTool]
    [Description("Compiles the .NET project using dotnet build")]
    public ToolResponse CompileProject() => new(Run("build"));

    [McpServerTool]
    [Description("Runs all tests in the .NET project using dotnet test")]
    public ToolResponse RunTests() => new(Run("test"));

    private string Run(string args)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = args,
            WorkingDirectory = Environment.CurrentDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        psi.EnvironmentVariables["LOCALAPPDATA"] = _settings.LocalAppData ?? Path.Join(_settings.UserHome, "AppData", "Local");
        psi.EnvironmentVariables["APPDATA"] = _settings.AppData ?? Path.Join(_settings.UserHome, "AppData", "Roaming");
        psi.EnvironmentVariables["ProgramFiles"] = _settings.ProgramFiles ?? @"C:\Program Files";

        try
        {
            using var process = Process.Start(psi)!;
            var stdout = process.StandardOutput.ReadToEnd();
            var stderr = process.StandardError.ReadToEnd();
            process.WaitForExit();
            return stdout + stderr;
        }
        catch (Exception exception)
        {
            return exception.ToString();
        }
    }
}
