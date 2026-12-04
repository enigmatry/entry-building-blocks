using System.Globalization;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Enigmatry.Entry.BlobStorage.Models;

namespace Enigmatry.Entry.BlobStorage.Azure;

internal class AzureBlobStorage(BlobContainerClient container, AzureBlobStorageSettings options)
    : IBlobStorage
{
    protected AzureBlobStorageSettings Settings { get; } = options;
    protected BlobContainerClient Container { get; } = container;

    public string Name { get; } = container.Name;

    public string BuildResourcePath(string relativePath) =>
        !string.IsNullOrWhiteSpace(relativePath)
            ? GetBlobClient(relativePath).Uri.AbsoluteUri
            : relativePath;

    public async Task<bool> ExistsAsync(string relativePath, CancellationToken cancellationToken = default) =>
        await GetBlobClient(relativePath).ExistsAsync(cancellationToken);

    public async Task AddAsync(string relativePath, Stream content, bool @override = false, CancellationToken cancellationToken = default)
    {
        var blob = GetBlobClient(relativePath);
        await blob.UploadAsync(content, @override, cancellationToken);

        var headers = ConfigureBlobHttpHeadersAsync(blob, cancellationToken);
        await blob.SetHttpHeadersAsync(headers, cancellationToken: cancellationToken);
    }

    public async Task<bool> RemoveAsync(string relativePath, CancellationToken cancellationToken = default) =>
        await GetBlobClient(relativePath).DeleteIfExistsAsync(cancellationToken: cancellationToken);

    public async Task<int> RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        BlobPathValidator.EnsureValidPrefix(prefix, nameof(prefix), allowEmpty: false);

        var count = 0;
        foreach (var blob in await ListByPrefixAsync(prefix, cancellationToken))
        {
            // The SDK trims a trailing '/', so a folder-marker blob would resolve to a different blob.
            if (!ResolvesToOwnBlob(blob.Name))
            {
                continue;
            }

            if (await Container.DeleteBlobIfExistsAsync(blob.Name, cancellationToken: cancellationToken))
            {
                count++;
            }
        }

        return count;
    }

    public async Task<Stream> GetAsync(string relativePath, CancellationToken cancellationToken = default) =>
        (await GetBlobClient(relativePath).DownloadAsync(cancellationToken)).Value.Content;

    [Obsolete("Use GetListByPrefixAsync instead. A '*' is only accepted as the last character and will no longer be supported in a future version.")]
    public async Task<IEnumerable<BlobDetails>> GetListAsync(string relativeUri, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(relativeUri))
        {
            throw new ArgumentException("Blob path cannot be empty. Use '*' to list all blobs.", nameof(relativeUri));
        }

        var prefix = relativeUri.Replace('\\', '/');
        if (prefix.EndsWith('*', StringComparison.Ordinal))
        {
            prefix = prefix[..^1];
        }

        BlobPathValidator.EnsureValidPrefix(prefix, nameof(relativeUri), allowEmpty: true);
        return await ListByPrefixAsync(prefix, cancellationToken);
    }

    public async Task<IEnumerable<BlobDetails>> GetListByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        BlobPathValidator.EnsureValidPrefix(prefix, nameof(prefix), allowEmpty: true);
        return await ListByPrefixAsync(prefix, cancellationToken);
    }

    public async Task CopyAsync(string relativePath, Uri absoluteUri, CancellationToken cancellationToken)
    {
        var blob = GetBlobClient(relativePath);
        EnsureCopySourceIsAllowed(absoluteUri);
        await blob.StartCopyFromUriAsync(absoluteUri, cancellationToken: cancellationToken);
    }

    public Task SetMetadataAsync(string relativePath, IDictionary<string, string> metadata,
        CancellationToken cancellationToken = default) => GetBlobClient(relativePath).SetMetadataAsync(metadata, cancellationToken: cancellationToken);

    public async Task<IDictionary<string, string>> GetMetadataAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var properties = await GetBlobClient(relativePath).GetPropertiesAsync(cancellationToken: cancellationToken);
        return properties?.Value.Metadata ?? new Dictionary<string, string>();
    }

    internal virtual BlobHttpHeaders ConfigureBlobHttpHeadersAsync(BlobClient blob, CancellationToken cancellationToken = default)
    {
        var headers = new BlobHttpHeaders
        {
#pragma warning disable CA1308
            ContentType = Path.GetExtension(blob.Name).ToLower(CultureInfo.InvariantCulture) switch
#pragma warning restore CA1308
            {
                ".pdf" => "application/pdf",
                ".svg" => "image/svg+xml",
                _ => "application/octet-stream"
            }
        };
        if (Settings.CacheTimeout > 0)
        {
            headers.CacheControl = $"public, max-age={Settings.CacheTimeout}";
        }

        return headers;
    }

    private BlobClient GetBlobClient(string relativePath)
    {
        BlobPathValidator.EnsureValidPath(relativePath, nameof(relativePath));

        // Defence in depth: the SDK normalizes the URI, so make sure the blob still resolves to this container and path.
        if (!ResolvesToOwnBlob(relativePath))
        {
            throw new ArgumentException($"Blob path '{relativePath}' does not resolve to a blob in container '{Container.Name}'.", nameof(relativePath));
        }

        return Container.GetBlobClient(relativePath);
    }

    private bool ResolvesToOwnBlob(string blobName)
    {
        var blob = Container.GetBlobClient(blobName);
        return blob.BlobContainerName == Container.Name && blob.Name == blobName;
    }

    // Shared Key authorizes a copy source in the same storage account, which would bypass the container boundary.
    private void EnsureCopySourceIsAllowed(Uri source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var sourceBlob = new BlobUriBuilder(source);
        var isSameAccount = string.Equals(sourceBlob.AccountName, Container.AccountName, StringComparison.OrdinalIgnoreCase);
        if (isSameAccount && sourceBlob.BlobContainerName != Container.Name)
        {
            throw new ArgumentException(
                $"Copy source must be in container '{Container.Name}' when it is in the same storage account.", nameof(source));
        }
    }

    private async Task<IEnumerable<BlobDetails>> ListByPrefixAsync(string prefix, CancellationToken cancellationToken)
    {
        var blobs = new List<BlobDetails>();
        await foreach (var blob in Container.GetBlobsAsync(traits: BlobTraits.Metadata, states: BlobStates.None,
                           prefix: prefix, cancellationToken: cancellationToken))
        {
            blobs.Add(new BlobDetails(blob.Name, blob.Metadata));
        }

        return blobs;
    }
}
