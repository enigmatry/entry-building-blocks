using Azure.Storage.Blobs;
using Enigmatry.Entry.BlobStorage.Azure;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.BlobStorage.Tests;

[Category("unit")]
public class AzureBlobStorageFixture
{
#pragma warning disable CS8618
    private AzureBlobStorage _blobStorage;
#pragma warning restore CS8618
    private const string AccountName = "testaccount";
    private const string ContainerName = "testContainer";
    private const string ResourceName = "testResource.pdf";
    private const string TraversalPath = "../other/secret.pdf";


    [SetUp]
    public void Setup()
    {
        var settings = Options.Create(new AzureBlobStorageSettings()
        {
            AccountName = AccountName,
            AccountKey = "8ab4k8YGxQMhcAhN8S3M9R2COIVbSD3yC7HIuh5GKw1+CPamPjPQskRU97uZfKvK7C/XrZyCeDP2XUIedwRYYw==",
            CacheTimeout = 600
        });

        var container = new BlobContainerClient(settings.Value.ConnectionString, ContainerName);
        _blobStorage = new AzureBlobStorage(container, settings.Value);
    }

    [TestCase(ResourceName)]
    [TestCase("documents/2026/" + ResourceName)]
    public void TestResourcePath(string relativePath)
    {
        var path = _blobStorage.BuildResourcePath(relativePath);
        path.ShouldBe($"https://{AccountName}.blob.core.windows.net/{ContainerName}/{relativePath}");
    }

    [TestCase(TraversalPath)]
    [TestCase("documents/../../other/secret.pdf")]
    [TestCase("./secret.pdf")]
    [TestCase("documents/./secret.pdf")]
    [TestCase("/secret.pdf")]
    [TestCase("\\secret.pdf")]
    [TestCase("documents\\secret.pdf")]
    [TestCase("documents//secret.pdf")]
    [TestCase("documents/")]
    [TestCase("*")]
    [TestCase("documents/*")]
    [TestCase("documents/secret\u0001.pdf")]
    public void BuildResourcePathRejectsInvalidPath(string relativePath) =>
        Should.Throw<ArgumentException>(() => _blobStorage.BuildResourcePath(relativePath));

    private static IEnumerable<TestCaseData> BlobOperations()
    {
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.ExistsAsync(TraversalPath))).SetArgDisplayNames("Exists");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.AddAsync(TraversalPath, Stream.Null))).SetArgDisplayNames("Add");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.RemoveAsync(TraversalPath))).SetArgDisplayNames("Remove");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.RemoveAsync("documents/*"))).SetArgDisplayNames("RemoveWithWildcard");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetAsync(TraversalPath))).SetArgDisplayNames("Get");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.CopyAsync(TraversalPath, new Uri("https://example.com/source.pdf"), CancellationToken.None))).SetArgDisplayNames("Copy");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.SetMetadataAsync(TraversalPath, new Dictionary<string, string>()))).SetArgDisplayNames("SetMetadata");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetMetadataAsync(TraversalPath))).SetArgDisplayNames("GetMetadata");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetListByPrefixAsync("../other/"))).SetArgDisplayNames("GetListByPrefix");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.RemoveByPrefixAsync("../other/"))).SetArgDisplayNames("RemoveByPrefix");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.RemoveByPrefixAsync(""))).SetArgDisplayNames("RemoveByEmptyPrefix");
#pragma warning disable CS0618
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetListAsync("../other/*"))).SetArgDisplayNames("GetListWithTraversal");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetListAsync("documents/*/sub/*"))).SetArgDisplayNames("GetListWithInnerWildcard");
#pragma warning restore CS0618
    }

    [TestCaseSource(nameof(BlobOperations))]
    public async Task BlobOperationRejectsInvalidPath(Func<IBlobStorage, Task> operation) =>
        await Should.ThrowAsync<ArgumentException>(() => operation(_blobStorage));

    [TestCase("documents/", false)]
    [TestCase("documents/report-", false)]
    [TestCase("", true)]
    public void PrefixIsAccepted(string prefix, bool allowEmpty) =>
        Should.NotThrow(() => BlobPathValidator.EnsureValidPrefix(prefix, nameof(prefix), allowEmpty));

    [Test]
    public void TestBlobHttpHeaders()
    {
        var blob = new BlobClient(new Uri($"https://{AccountName}.blob.core.windows.net/{ContainerName}/{ResourceName}"));
        var headers = _blobStorage.ConfigureBlobHttpHeadersAsync(blob);
        headers.CacheControl.ShouldBe("public, max-age=600");
        headers.ContentType.ShouldBe("application/pdf");
    }
}
