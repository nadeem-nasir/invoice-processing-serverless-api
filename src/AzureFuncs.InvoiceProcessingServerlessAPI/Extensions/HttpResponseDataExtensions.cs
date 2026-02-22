namespace AzureFuncs.InvoiceProcessingServerlessAPI.Extensions;
public static class HttpResponseDataExtensions
{
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new() {
        PropertyNameCaseInsensitive = true
    };
    /// <summary>
    /// // extension method to parse the body of HttpRequestData into an object of type T
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="request"></param>
    /// <returns></returns>
    public static async Task<T> ParseBodyAsync<T>(this HttpRequestData request)
    {
        ArgumentException.ThrowIfNullOrEmpty(nameof(request));

        ArgumentException.ThrowIfNullOrEmpty(nameof(request.Body));
               
        // read the body as a stream
        using var stream = request.Body;

        return await JsonSerializer.DeserializeAsync<T>(stream, _jsonSerializerOptions) ?? default!;
    }
}
