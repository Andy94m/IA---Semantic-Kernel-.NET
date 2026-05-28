using System.ComponentModel.DataAnnotations;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

var builder = Kernel.CreateBuilder().AddOpenAIChatCompletion(
    modelId: "docker.io/qwen3:0.6B-F16",
    apiKey: "ClaveGenerica",
    endpoint: new Uri("http://localhost:12434/engines/llama.cpp/cpp/v1")
);

var kernel = builder.Build();

var chatHistory = new ChatHistory();

string userInput;

var chatCompletion = kernel.GetRequiredService<IChatCompletionService>();

do
{
    Console.Write("User: ");
    userInput = Console.ReadLine() ?? string.Empty;

    if (!string.IsNullOrEmpty(userInput))
    {
        chatHistory.AddUserMessage(userInput);
        
        var response = await chatCompletion.GetChatMessageContentAsync(chatHistory, kernel: kernel);
        
        Console.WriteLine("Generando respuesta...");
        var assistantMessage = response;

        chatHistory.AddAssistantMessage(assistantMessage.ToString());

        Console.WriteLine($"Assistant: {assistantMessage}");
        
    }
} while (!string.Equals(userInput, "exit", StringComparison.OrdinalIgnoreCase));