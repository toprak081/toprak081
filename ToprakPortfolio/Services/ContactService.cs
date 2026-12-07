using System.Text.Json;
using ToprakPortfolio.Models;

namespace ToprakPortfolio.Services;

public interface IContactService
{
    Task SaveAsync(ContactMessage message);
}

/// <summary>Gelen mesajları App_Data/messages.json dosyasına kaydeder.</summary>
public class ContactService(IWebHostEnvironment env, ILogger<ContactService> logger) : IContactService
{
    private static readonly SemaphoreSlim Lock = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    private readonly string _path = Path.Combine(env.ContentRootPath, "App_Data", "messages.json");

    public async Task SaveAsync(ContactMessage message)
    {
        message.SentAt = DateTime.Now;
        await Lock.WaitAsync();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            var list = File.Exists(_path)
                ? JsonSerializer.Deserialize<List<ContactMessage>>(await File.ReadAllTextAsync(_path)) ?? []
                : [];
            list.Add(message);
            await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(list, JsonOptions));
            logger.LogInformation("Yeni mesaj: {Name} - {Subject}", message.Name, message.Subject);
        }
        finally
        {
            Lock.Release();
        }
    }
}
