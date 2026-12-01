
namespace Plantarium.Modules.Shared.Application.Interfaces;

public class ImageValidator(HttpClient httpClient) : IImageService
{
    public async Task ValidateUrlImageAsync(
        string? url,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrEmpty(url))
            return; // url can be empty

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            throw new ArgumentException("Invalid URL", nameof(url));

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, uri);
            using var response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
                throw new ArgumentException("Server image not reachable", nameof(url));

            // validate that is a image
            var contentType = response.Content.Headers.ContentType?.MediaType;
            if (contentType == null || !contentType.StartsWith("image/"))
                throw new ArgumentException("URL is not an image", nameof(url));
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            throw new ArgumentException("Error occurred while validating image", nameof(url));
        }
    }
}
