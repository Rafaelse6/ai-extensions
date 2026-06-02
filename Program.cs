using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using OllamaSharp;

const string openAiKey = "CHAVE_DO_OPEN_AI";
var uri = new Uri("http://localhost:11434/");

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

IDistributedCache cache = new MemoryDistributedCache(Options.Create(new Microsoft.Extensions.Caching.Memory.MemoryDistributedCacheOptions()));

var client = app.Environment.IsDevelopment() ? new OllamaApiClient(uri, "phi3:latest")
            : new OpenAI.Chat.ChatClient("gpt-4o-mini", openAiKey)
            .AsIChatClient();


var cachedClient = new ChatClientBuilder(client).UseDistributedCache(cache).Build();

app.MapPost("/", async (Question question) =>
{
    var response = await client.GetResponseAsync(question.Prompt);
    return Results.Ok(response.Text);
});

app.MapPost("/v2", async (Question question) =>
{
    var response = await client.GetResponseAsync([
        new ChatMessage(ChatRole.System, "You are a very technical weather expert. Answer me with just 10 words."),
        new ChatMessage(ChatRole.User, question.Prompt)

    ]);
    return Results.Ok(response.Text);
});


app.MapPost("/v3", async (Question question) =>
{
    var response = await cachedClient.GetResponseAsync([
        new ChatMessage(ChatRole.System, "You are a very technical weather expert. Answer me with just 10 words."),
        new ChatMessage(ChatRole.User, question.Prompt)

    ]);
    return Results.Ok(response.Text);
});

app.Run();

public record Question(string Prompt);