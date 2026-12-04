using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Enigmatry.Entry.BlobStorage.Azure;
using FakeItEasy;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.BlobStorage.Tests;

[Category("unit")]
public class AzureBlobStorageFixture
{
#pragma warning disable CS8618
    private AzureBlobStorage _blobStorage;
    private BlobContainerClient _container;
    private string _connectionString;
#pragma warning restore CS8618
    private const string AccountName = "testaccount";
    private const string ContainerName = "testContainer";
    private const string ResourceName = "testResource.pdf";
    private const string TraversalPath = "../other/secret.pdf";
    private const string CopyDestination = "documents/copy.pdf";


    [SetUp]
    public void Setup()
    {
        var settings = Options.Create(new AzureBlobStorageSettings()
        {
            AccountName = AccountName,
            AccountKey = "8ab4k8YGxQMhcAhN8S3M9R2COIVbSD3yC7HIuh5GKw1+CPamPjPQskRU97uZfKvK7C/XrZyCeDP2XUIedwRYYw==",
            CacheTimeout = 600
        });

        _connectionString = settings.Value.ConnectionString;
        _container = A.Fake<BlobContainerClient>(options => options
            .WithArgumentsForConstructor(() => new BlobContainerClient(_connectionString, ContainerName))
            .CallsBaseMethods());
        _blobStorage = new AzureBlobStorage(_container, settings.Value);
    }

    [TestCase(ResourceName, ResourceName)]
    [TestCase("documents/2026/" + ResourceName, "documents/2026/" + ResourceName)]
    [TestCase("documents/a b.pdf", "documents/a%20b.pdf")]
    [TestCase("résumé.pdf", "r%C3%A9sum%C3%A9.pdf")]
    [TestCase("a%20b.pdf", "a%2520b.pdf")]
    [TestCase("a#b.pdf", "a%23b.pdf")]
    public void TestResourcePath(string relativePath, string expectedPath)
    {
        var path = _blobStorage.BuildResourcePath(relativePath);
        path.ShouldBe($"https://{AccountName}.blob.core.windows.net/{ContainerName}/{expectedPath}");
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
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.CopyAsync(CopyDestination, new Uri($"https://{AccountName}.blob.core.windows.net/private/secret.pdf"), CancellationToken.None))).SetArgDisplayNames("CopyFromOtherContainer");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.CopyAsync(CopyDestination, new Uri($"https://{AccountName}-secondary.blob.core.windows.net/private/secret.pdf"), CancellationToken.None))).SetArgDisplayNames("CopyFromOtherContainerOnSecondary");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.CopyAsync(CopyDestination, new Uri($"https://{AccountName}.blob.core.windows.net/{ContainerName}/../private/secret.pdf"), CancellationToken.None))).SetArgDisplayNames("CopyFromOtherContainerByTraversal");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.SetMetadataAsync(TraversalPath, new Dictionary<string, string>()))).SetArgDisplayNames("SetMetadata");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetMetadataAsync(TraversalPath))).SetArgDisplayNames("GetMetadata");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetListByPrefixAsync("../other/"))).SetArgDisplayNames("GetListByPrefix");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.RemoveByPrefixAsync("../other/"))).SetArgDisplayNames("RemoveByPrefix");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.RemoveByPrefixAsync(""))).SetArgDisplayNames("RemoveByEmptyPrefix");
#pragma warning disable CS0618
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetListAsync(""))).SetArgDisplayNames("GetListWithEmptyPath");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetListAsync("../other/*"))).SetArgDisplayNames("GetListWithTraversal");
        yield return new TestCaseData((Func<IBlobStorage, Task>)(s => s.GetListAsync("documents/*/sub/*"))).SetArgDisplayNames("GetListWithInnerWildcard");
#pragma warning restore CS0618
    }

    [TestCaseSource(nameof(BlobOperations))]
    public async Task BlobOperationRejectsInvalidPath(Func<IBlobStorage, Task> operation) =>
        await Should.ThrowAsync<ArgumentException>(() => operation(_blobStorage));

    [TestCase("documents/")]
    [TestCase("documents/report-")]
    [TestCase("")]
    public async Task GetListByPrefixPassesPrefix(string prefix)
    {
        ListingReturns(prefix, prefix + "a.pdf");

        var blobs = await _blobStorage.GetListByPrefixAsync(prefix);

        blobs.Select(blob => blob.Name).ShouldBe([prefix + "a.pdf"]);
    }

    [TestCase("documents/*", "documents/")]
    [TestCase("documents\\*", "documents/")]
    [TestCase("documents/report-*", "documents/report-")]
    [TestCase("documents/a.pdf", "documents/a.pdf")]
    [TestCase("*", "")]
    public async Task GetListPassesPrefixWithoutTrailingWildcard(string relativeUri, string expectedPrefix)
    {
        ListingReturns(expectedPrefix, expectedPrefix + "a.pdf");

#pragma warning disable CS0618
        var blobs = await _blobStorage.GetListAsync(relativeUri);
#pragma warning restore CS0618

        blobs.Select(blob => blob.Name).ShouldBe([expectedPrefix + "a.pdf"]);
    }

    [Test]
    public async Task RemoveByPrefixDeletesListedBlobsAndSkipsFolderMarkers()
    {
        ListingReturns("documents/", "documents/", "documents/a.pdf", "documents/b.pdf");
        A.CallTo(() => _container.DeleteBlobIfExistsAsync(A<string>._, A<DeleteSnapshotsOption>._, A<BlobRequestConditions>._, A<CancellationToken>._))
            .ReturnsLazily((string name, DeleteSnapshotsOption _, BlobRequestConditions _, CancellationToken _) =>
                Task.FromResult(Response.FromValue(name != "documents/b.pdf", A.Fake<Response>())));

        var count = await _blobStorage.RemoveByPrefixAsync("documents/");

        count.ShouldBe(1);
        A.CallTo(() => _container.DeleteBlobIfExistsAsync("documents/a.pdf", A<DeleteSnapshotsOption>._, A<BlobRequestConditions>._, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => _container.DeleteBlobIfExistsAsync("documents/b.pdf", A<DeleteSnapshotsOption>._, A<BlobRequestConditions>._, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => _container.DeleteBlobIfExistsAsync("documents/", A<DeleteSnapshotsOption>._, A<BlobRequestConditions>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }

    [TestCase($"https://{AccountName}.blob.core.windows.net/{ContainerName}/documents/source.pdf")]
    [TestCase("https://example.com/source.pdf")]
    [TestCase("http://127.0.0.1:10000/devstoreaccount1/private/source.pdf")]
    public async Task CopyStartsCopyFromAllowedSource(string source)
    {
        var blob = A.Fake<BlobClient>(options => options
            .WithArgumentsForConstructor(() => new BlobClient(_connectionString, ContainerName, CopyDestination))
            .CallsBaseMethods());
        A.CallTo(blob).Where(call => call.Method.Name == nameof(BlobClient.StartCopyFromUriAsync))
            .WithReturnType<Task<CopyFromUriOperation>>()
            .Returns(Task.FromResult(A.Fake<CopyFromUriOperation>()));
        A.CallTo(() => _container.GetBlobClient(CopyDestination)).Returns(blob);

        await _blobStorage.CopyAsync(CopyDestination, new Uri(source), CancellationToken.None);

        A.CallTo(blob).Where(call => call.Method.Name == nameof(BlobClient.StartCopyFromUriAsync)
                                     && Equals(call.Arguments[0], new Uri(source)))
            .MustHaveHappenedOnceExactly();
    }

    [Test]
    public void TestBlobHttpHeaders()
    {
        var blob = new BlobClient(new Uri($"https://{AccountName}.blob.core.windows.net/{ContainerName}/{ResourceName}"));
        var headers = _blobStorage.ConfigureBlobHttpHeadersAsync(blob);
        headers.CacheControl.ShouldBe("public, max-age=600");
        headers.ContentType.ShouldBe("application/pdf");
    }

    private void ListingReturns(string prefix, params string[] names)
    {
        var items = names.Select(name => BlobsModelFactory.BlobItem(name: name, metadata: new Dictionary<string, string>())).ToList();
        A.CallTo(() => _container.GetBlobsAsync(A<BlobTraits>._, A<BlobStates>._, prefix, A<CancellationToken>._))
            .Returns(AsyncPageable<BlobItem>.FromPages([Page<BlobItem>.FromValues(items, null, A.Fake<Response>())]));
    }
}
