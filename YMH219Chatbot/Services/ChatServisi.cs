using System.Net.Http.Json;
using System.Text.Json;
using YMH219Chatbot.Models;

namespace YMH219Chatbot.Services;

public sealed class ChatServisi : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly List<ChatMessage> _history = new();
    private string _systemPrompt;

    public string EndpointUrl { get; set; } = "http://localhost:11434/api/chat";
    public string ModelName { get; set; } = "llama3.2";

    public ChatServisi(string systemPrompt = "Sen yardımcı bir ders asistanısın. Kısa ve net yanıt ver.")
    {
        _systemPrompt = systemPrompt;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
    }

    public IReadOnlyList<ChatMessage> History => _history;

    public void SetSystemPrompt(string prompt) =>
        _systemPrompt = string.IsNullOrWhiteSpace(prompt) ? "Sen yardımcı bir ders asistanısın." : prompt.Trim();

    public void ClearHistory() => _history.Clear();

    public void LoadHistory(IEnumerable<ChatMessage> messages)
    {
        _history.Clear();
        foreach (var m in messages)
        {
            if (!string.IsNullOrWhiteSpace(m.Content))
                _history.Add(new ChatMessage { Role = m.Role, Content = m.Content });
        }
    }

    public async Task<string> SendMessageAsync(string userMessage, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(userMessage))
            return "Lütfen boş olmayan bir mesaj yazın.";

        _history.Add(new ChatMessage { Role = "user", Content = userMessage.Trim() });

        var payloadMessages = new List<object> { new { role = "system", content = _systemPrompt } };
        payloadMessages.AddRange(_history.Select(m => new { role = m.Role, content = m.Content }));

        var requestBody = new { model = ModelName, messages = payloadMessages, stream = false };

        try
        {
            using var response = await _httpClient.PostAsJsonAsync(EndpointUrl, requestBody, ct);
            if (!response.IsSuccessStatusCode)
            {
                _history.RemoveAt(_history.Count - 1);
                return $"Servis hatası ({(int)response.StatusCode}): {response.ReasonPhrase}";
            }

            using var doc = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(ct),
                cancellationToken: ct);

            var reply = doc.RootElement.TryGetProperty("message", out var msgEl) &&
                        msgEl.TryGetProperty("content", out var contentEl)
                ? contentEl.GetString() ?? string.Empty
                : string.Empty;

            if (string.IsNullOrWhiteSpace(reply))
            {
                _history.RemoveAt(_history.Count - 1);
                return "Modelden boş yanıt döndü.";
            }

            _history.Add(new ChatMessage { Role = "assistant", Content = reply });
            return reply;
        }
        catch (TaskCanceledException)
        {
            _history.RemoveAt(_history.Count - 1);
            return "İstek zaman aşımına uğradı veya iptal edildi.";
        }
        catch (HttpRequestException ex)
        {
            _history.RemoveAt(_history.Count - 1);
            return $"LLM servisine erişilemedi. Ollama çalışıyor mu? Detay: {ex.Message}";
        }
        catch (JsonException ex)
        {
            _history.RemoveAt(_history.Count - 1);
            return $"Yanıt JSON formatı okunamadı: {ex.Message}";
        }
    }

    public void Dispose() => _httpClient.Dispose();
}

