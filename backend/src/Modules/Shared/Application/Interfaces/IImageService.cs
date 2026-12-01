namespace Plantarium.Modules.Shared.Application.Interfaces;

public interface IImageService
{
    Task ValidateUrlImageAsync(string? url, CancellationToken cancellationToken = default);
}
