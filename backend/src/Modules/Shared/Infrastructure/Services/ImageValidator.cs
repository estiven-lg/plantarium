
namespace Plantarium.Modules.Shared.Application.Interfaces;

public class ImageValidator(HttpClient httpClient) : IImageService
{
    public async Task ValidateUrlImageAsync(
        string? url,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Invalid URL", nameof(url));
        }

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);

            using var response = await httpClient.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken
            );

            if (!response.IsSuccessStatusCode)
            {
                throw new ArgumentException(
                    $"Image server returned {(int)response.StatusCode}",
                    nameof(url)
                );
            }

            var contentType = response.Content.Headers.ContentType?.MediaType;

            if (contentType is null ||
                !contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "URL does not point to an image",
                    nameof(url)
                );
            }
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (HttpRequestException ex)
        {
            throw new ArgumentException(
                "Error occurred while validating image",
                nameof(url),
                ex
            );
        }
    }
}
