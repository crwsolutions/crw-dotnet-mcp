using CrwDotNetMcpServer;
using Spectre.Console.Cli;

var app = new CommandApp<DotNetMcpServerCommand>();
return app.Run(args);
