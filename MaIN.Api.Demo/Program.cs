using MaIN.Core;
using MaIN.Core.Hub;
using MaIN.Domain.Entities;
using MaIN.Domain.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMaIN(builder.Configuration);
builder.Services.AddOpenApi();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.Services.UseMaIN();
var context = AIHub.Chat()
    .WithCustomModel("deepseek-uncensored", @"C:\WiseDev\MaIN.Models\deepseek-uncensored.gguf")
    .WithSystemPrompt("You are an assistant. Answer the question as best you can.");

app.MapPost("/ask", async (Request req) =>
    {
        var response = await context
            .WithInferenceParams(new InferenceParams(){ Temperature = req.Temperature })
            .WithMessage(req.Prompt)
            .CompleteAsync(interactive: true);

        return new Response(
            response.Message.Content,
            DateTime.Now);
    })
    .WithName("AskAi");

app.Run();

record Request(string Prompt, float Temperature);

record Response(string Answer, DateTime Date);
