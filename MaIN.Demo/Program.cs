
using System.Drawing;
using MaIN.Core;
using MaIN.Core.Hub;
using MaIN.Core.Hub.Utils;
using MaIN.Domain.Configuration;
using MaIN.Domain.Entities;
using MaIN.Services.Services.Abstract;
using Console = Colorful.Console;

MaINBootstrapper.Initialize();
INotificationService.Disable = true;

var mcpAgentContext = await AIHub.Agent()
    .WithBackend(BackendType.OpenAi)
    .WithMcpConfig(new Mcp
    {
        Name = "Exa Search",
        Arguments = ["-y", "exa-mcp-server"],
        Command = "npx",
        EnvironmentVariables = {{"EXA_API_KEY","<key>"}},
        Model = "gpt-4o-mini"
    })
    .WithModel("gpt-4o-mini")
    .WithSteps(StepBuilder.Instance
        .Mcp()
        .Build())
    .CreateAsync();

Console.Write("Prompt: ", Color.BlueViolet);
var prompt = Console.ReadLine();
var result = await mcpAgentContext.ProcessAsync(prompt);
Console.WriteLineFormatted($"Output: {result.Message.Content}", Color.Yellow);