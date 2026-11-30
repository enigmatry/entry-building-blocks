using Enigmatry.Entry.BlobStorage.Models;
using JetBrains.Annotations;

namespace Enigmatry.Entry.BlobStorage;

/// <remarks>
/// Every <c>relativeUri</c> must be a blob path inside the container: '/'-separated, without a leading '/',
/// without '.', '..' or empty segments, without '\', '*' or control characters.
/// Invalid paths throw <see cref="ArgumentException"/>. Never build a path from a client-supplied file name.
/// </remarks>
[PublicAPI]
public interface IBlobStorage
{
    string Name { get; }
    string BuildResourcePath(string relativeUri);
    Task<bool> ExistsAsync(string relativeUri, CancellationToken cancellationToken = default);
    Task AddAsync(string relativeUri, Stream content, bool @override = false, CancellationToken cancellationToken = default);
    Task<bool> RemoveAsync(string relativeUri, CancellationToken cancellationToken = default);

    /// <returns>The number of deleted blobs.</returns>
    Task<int> RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);

    Task<Stream> GetAsync(string relativeUri, CancellationToken cancellationToken = default);

    [Obsolete("Use GetListByPrefixAsync instead. A '*' is only accepted as the last character and will no longer be supported in a future version.")]
    Task<IEnumerable<BlobDetails>> GetListAsync(string relativeUri, CancellationToken cancellationToken = default);

    Task<IEnumerable<BlobDetails>> GetListByPrefixAsync(string prefix, CancellationToken cancellationToken = default);
    Task CopyAsync(string relativeUri, Uri absoluteUri, CancellationToken cancellationToken);
    Task SetMetadataAsync(string relativeUri, IDictionary<string, string> metadata, CancellationToken cancellationToken = default);
    Task<IDictionary<string, string>> GetMetadataAsync(string relativeUri, CancellationToken cancellationToken = default);
}
