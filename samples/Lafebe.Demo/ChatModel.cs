using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Lafebe.Demo;

/// <summary>A language model that answers one request at a time and remembers nothing.</summary>
public interface IChatModel
{
    /// <param name="instructions">What the model has to do.</param>
    /// <param name="message">What it has to do it with.</param>
    /// <returns>The raw text of the model, which may be anything.</returns>
    /// <exception cref="ModelException">There is no text.</exception>
    Task<string> Complete(string instructions, string message, CancellationToken cancel);
}

/// <summary>Why a model was of no use.</summary>
public enum ModelTrouble
{
    /// <summary>Nothing answers at the address, or the browser may not call it from this page.</summary>
    NoConnection,

    /// <summary>The key is missing, wrong or not allowed to do this.</summary>
    KeyRejected,

    /// <summary>The address knows no such model.</summary>
    NoSuchModel,

    /// <summary>It took too long.</summary>
    TooSlow,

    /// <summary>The service answered, but did not do it, for example because the quota is used up.</summary>
    Refused,

    /// <summary>What came back makes no sense.</summary>
    Nonsense
}

/// <summary>Says only what kind of trouble it was: no address, no key and no words of the service.</summary>
public sealed class ModelException : Exception
{
    public ModelException(ModelTrouble trouble) : base($"The model could not be used: {trouble}.") => Trouble = trouble;

    public ModelTrouble Trouble { get; }
}

/// <summary>What is wrong with the settings of a connection.</summary>
public enum ConnectionMistake
{
    None,
    NoAddress,
    NoModel,
    BadKey,

    /// <summary>The key would travel through the network for everybody to read.</summary>
    KeyWithoutEncryption
}

/// <summary>Where a model is and how it is called. Kept in memory only.</summary>
public sealed class ModelConnection
{
    /// <summary>Ollama on this computer.</summary>
    public const string OllamaAddress = "http://localhost:11434/v1";

    private const string ChatPath = "/chat/completions";

    private ModelConnection(Uri chat, string model, string key)
    {
        Chat = chat;
        Model = model;
        Key = key;
    }

    /// <summary>The address for chat requests.</summary>
    public Uri Chat { get; }

    public string Model { get; }

    /// <summary>Empty if there is none.</summary>
    internal string Key { get; }

    // The key must not appear anywhere by accident.
    public override string ToString() => $"{Model} at {Chat.Host}";

    /// <summary>Null, and why, if the settings cannot work.</summary>
    public static ModelConnection? From(string address, string model, string key, out ConnectionMistake mistake)
    {
        (address, model, key) = (address.Trim(), model.Trim(), key.Trim());
        mistake = ConnectionMistake.None;
        if (!Uri.TryCreate(address, UriKind.Absolute, out Uri? uri) || uri.Scheme is not ("http" or "https")
            || uri.UserInfo != "" || uri.Query != "" || uri.Fragment != "")
            mistake = ConnectionMistake.NoAddress;
        else if (model == "")
            mistake = ConnectionMistake.NoModel;
        else if (key.Any(sign => sign is <= ' ' or > '~'))
            mistake = ConnectionMistake.BadKey;
        else if (key != "" && uri.Scheme == "http" && !uri.IsLoopback)
            mistake = ConnectionMistake.KeyWithoutEncryption;
        if (mistake != ConnectionMistake.None)
            return null;

        string path = uri!.AbsolutePath.TrimEnd('/');
        if (path == "")
            path = "/v1";
        if (!path.EndsWith(ChatPath, StringComparison.Ordinal))
            path += ChatPath;
        return new ModelConnection(new Uri(uri.GetLeftPart(UriPartial.Authority) + path), model, key);
    }
}

/// <summary>What the visitor enters to connect a model.</summary>
public sealed class ConnectionForm
{
    private string _address = ModelConnection.OllamaAddress;

    /// <summary>Another address empties the key, so that the key of one service never goes to another by accident.</summary>
    public string Address
    {
        get => _address;
        set
        {
            if (value != _address)
                Key = "";
            _address = value;
        }
    }

    public string Model { get; set; } = "";

    public string Key { get; set; } = "";

    /// <summary>Null, and why, if this cannot work.</summary>
    public ModelConnection? Check(out ConnectionMistake mistake) => ModelConnection.From(Address, Model, Key, out mistake);
}

/// <summary>
/// Any service with the chat address of OpenAI; Ollama has one too. The key goes to that address and nowhere else.
/// </summary>
public sealed class OpenAiChatModel : IChatModel
{
    private const int LongestAnswer = 200_000;

    private readonly HttpClient _http;
    private readonly ModelConnection _connection;
    private bool _plain;

    public OpenAiChatModel(HttpClient http, ModelConnection connection)
    {
        _http = http;
        _connection = connection;
    }

    public async Task<string> Complete(string instructions, string message, CancellationToken cancel)
    {
        try
        {
            (HttpStatusCode status, string body) = await Send(instructions, message, _plain, cancel);
            bool plain = _plain;
            if (status == HttpStatusCode.BadRequest && !plain)
            {
                // Not every service knows every wish, so ask again without them.
                plain = true;
                (status, body) = await Send(instructions, message, plain, cancel);
            }
            string text = status switch
            {
                HttpStatusCode.OK => ContentOf(body),
                HttpStatusCode.Unauthorized => throw new ModelException(ModelTrouble.KeyRejected),
                HttpStatusCode.Forbidden when _connection.Key != "" => throw new ModelException(ModelTrouble.KeyRejected),
                HttpStatusCode.NotFound => throw new ModelException(ModelTrouble.NoSuchModel),
                HttpStatusCode.RequestTimeout or HttpStatusCode.GatewayTimeout => throw new ModelException(ModelTrouble.TooSlow),
                _ => throw new ModelException(ModelTrouble.Refused)
            };
            // Only now it is certain that the wishes were the problem, and they are left out from now on.
            _plain = plain;
            return text;
        }
        catch (Exception problem) when (problem is HttpRequestException or IOException)
        {
            // Without the original: its words may name the address.
            throw new ModelException(ModelTrouble.NoConnection);
        }
    }

    private async Task<(HttpStatusCode, string)> Send(string instructions, string message, bool plain, CancellationToken cancel)
    {
        var body = new JsonObject
        {
            ["model"] = _connection.Model,
            ["messages"] = new JsonArray(
                new JsonObject { ["role"] = "system", ["content"] = instructions },
                new JsonObject { ["role"] = "user", ["content"] = message }),
            ["stream"] = false
        };
        if (!plain)
        {
            // "none" switches off the thinking of models such as qwen3.5 in Ollama.
            body["reasoning_effort"] = "none";
            body["temperature"] = 0.3;
            body["max_tokens"] = 300;
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, _connection.Chat)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json")
        };
        if (_connection.Key != "")
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _connection.Key);
        request.SetBrowserRequestCredentials(BrowserRequestCredentials.Omit);
        request.SetBrowserRequestCache(BrowserRequestCache.NoStore);
        // A redirect could carry the request to another address.
        request.SetBrowserRequestOption("redirect", "error");
        request.SetBrowserRequestOption("referrerPolicy", "no-referrer");

        using HttpResponseMessage response = await _http.SendAsync(request, cancel);
        if (!response.IsSuccessStatusCode)
            return (response.StatusCode, "");
        // JSON is always UTF-8, whatever the service says about it.
        string text = Encoding.UTF8.GetString(await response.Content.ReadAsByteArrayAsync(cancel));
        return (response.StatusCode, text.TrimStart('\uFEFF'));
    }

    private static string ContentOf(string body)
    {
        try
        {
            if (body.Length > LongestAnswer)
                throw new ModelException(ModelTrouble.Nonsense);
            using JsonDocument answer = JsonDocument.Parse(body);
            return answer.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()
                ?? throw new ModelException(ModelTrouble.Nonsense);
        }
        catch (Exception problem) when (problem is JsonException or InvalidOperationException or KeyNotFoundException or IndexOutOfRangeException)
        {
            throw new ModelException(ModelTrouble.Nonsense);
        }
    }
}
