namespace Enigmatry.Entry.BlobStorage;

internal static class BlobPathValidator
{
    public static void EnsureValidPath(string relativePath, string paramName)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            throw new ArgumentException("Blob path cannot be empty.", paramName);
        }

        if (relativePath.Contains('*', StringComparison.Ordinal))
        {
            throw new ArgumentException(
                $"Blob path '{relativePath}' cannot contain '*'. Use {nameof(IBlobStorage.GetListByPrefixAsync)} or {nameof(IBlobStorage.RemoveByPrefixAsync)} to work with multiple blobs.",
                paramName);
        }

        EnsureValidSegments(relativePath, paramName, allowTrailingSlash: false);
    }

    public static void EnsureValidPrefix(string prefix, string paramName, bool allowEmpty)
    {
        ArgumentNullException.ThrowIfNull(prefix, paramName);

        if (prefix.Length == 0)
        {
            if (allowEmpty)
            {
                return;
            }

            throw new ArgumentException("Blob prefix cannot be empty.", paramName);
        }

        if (prefix.Contains('*', StringComparison.Ordinal))
        {
            throw new ArgumentException($"Blob prefix '{prefix}' cannot contain '*'.", paramName);
        }

        EnsureValidSegments(prefix, paramName, allowTrailingSlash: true);
    }

    private static void EnsureValidSegments(string path, string paramName, bool allowTrailingSlash)
    {
        if (path.Contains('\\', StringComparison.Ordinal))
        {
            throw new ArgumentException($"Blob path '{path}' cannot contain '\\'. Use '/' as separator.", paramName);
        }

        if (path.Any(char.IsControl))
        {
            throw new ArgumentException("Blob path cannot contain control characters.", paramName);
        }

        if (path.StartsWith('/', StringComparison.Ordinal))
        {
            throw new ArgumentException($"Blob path '{path}' cannot start with '/'.", paramName);
        }

        var segments = path.Split('/');
        var lastIndex = segments.Length - 1;
        for (var i = 0; i < segments.Length; i++)
        {
            var segment = segments[i];
            if (segment.Length == 0 && !(allowTrailingSlash && i == lastIndex))
            {
                throw new ArgumentException($"Blob path '{path}' cannot contain empty segments.", paramName);
            }

            if (segment is "." or "..")
            {
                throw new ArgumentException($"Blob path '{path}' cannot contain '.' or '..' segments.", paramName);
            }
        }
    }
}
