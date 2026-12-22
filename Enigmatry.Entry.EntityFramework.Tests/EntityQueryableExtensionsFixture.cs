using Enigmatry.Entry.Core.EntityFramework;
using Enigmatry.Entry.Core.Paging;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Shouldly;

namespace Enigmatry.Entry.EntityFramework.Tests;

[Category("unit")]
internal sealed class EntityQueryableExtensionsFixture
{
    private const string FirstItem = "a";
    private const string SecondItem = "b";
    private const string ThirdItem = "c";
    // Pinned as a literal so that raising PagingDefaults.MaxPageSize, a security boundary, fails a test.
    private const int DefaultMaxPageSize = 1000;

    private PagingDbContext _dbContext;

    [SetUp]
    public async Task SetUp()
    {
        var options = new DbContextOptionsBuilder<PagingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _dbContext = new PagingDbContext(options);
        _dbContext.Items.AddRange(new PagingItem { Name = ThirdItem }, new PagingItem { Name = FirstItem }, new PagingItem { Name = SecondItem });
        await _dbContext.SaveChangesAsync();
    }

    [TearDown]
    public async Task TearDown() => await _dbContext.DisposeAsync();

    [Test]
    public async Task PagedResponseReturnsRequestedPageInSortOrder()
    {
        var response = await _dbContext.Items.ToPagedResponseAsync(Request(pageNumber: 2, pageSize: 2));

        response.Items.Select(i => i.Name).ShouldBe([ThirdItem]);
        (response.PageNumber, response.PageSize, response.TotalCount).ShouldBe((2, 2, 3));
    }

    [Test]
    public async Task MaxValuePageSizeIsClampedToDefaultMaximum()
    {
        var response = await _dbContext.Items.ToPagedResponseAsync(Request(pageNumber: 1, pageSize: int.MaxValue));

        response.PageSize.ShouldBe(DefaultMaxPageSize);
    }

    [Test]
    public void SynchronousMaxValuePageSizeIsClampedToDefaultMaximum()
    {
        var response = _dbContext.Items.ToPagedResponse(Request(pageNumber: 1, pageSize: int.MaxValue));

        response.PageSize.ShouldBe(DefaultMaxPageSize);
    }

    [TestCase(3)]
    [TestCase(int.MaxValue)]
    public async Task PageSizeAboveGivenMaximumIsClampedToIt(int pageSize)
    {
        var response = await _dbContext.Items.ToPagedResponseAsync(Request(pageNumber: 1, pageSize), maxPageSize: 2);

        response.Items.Count().ShouldBe(2);
        response.PageSize.ShouldBe(2);
    }

    [TestCase(0)]
    [TestCase(int.MinValue)]
    public async Task PageSizeBelowOneIsClampedToOne(int pageSize)
    {
        var response = await _dbContext.Items.ToPagedResponseAsync(Request(pageNumber: 1, pageSize));

        response.Items.Count().ShouldBe(1);
        response.PageSize.ShouldBe(1);
    }

    [TestCase(0)]
    [TestCase(int.MinValue)]
    public async Task PageNumberBelowOneReturnsFirstPage(int pageNumber)
    {
        var response = await _dbContext.Items.ToPagedResponseAsync(Request(pageNumber, pageSize: 2));

        response.Items.Select(i => i.Name).ShouldBe([FirstItem, SecondItem]);
        response.PageNumber.ShouldBe(1);
    }

    [Test]
    public async Task PageNumberThatWouldOverflowSkipReturnsEmptyPage()
    {
        var response = await _dbContext.Items.ToPagedResponseAsync(Request(pageNumber: int.MaxValue, pageSize: 100));

        response.Items.ShouldBeEmpty();
        response.TotalCount.ShouldBe(3);
    }

    [TestCase(int.MaxValue, 2)]
    [TestCase(1, int.MaxValue)]
    public async Task LastPageWithinSkipRangeIsNotClamped(int pageSize, int pageNumber)
    {
        var response = await _dbContext.Items.ToPagedResponseAsync(Request(pageNumber, pageSize), maxPageSize: int.MaxValue);

        response.Items.ShouldBeEmpty();
        response.PageNumber.ShouldBe(pageNumber);
    }

    [Test]
    public void SynchronousPagedResponseClampsPageNumberAndPageSize()
    {
        var response = _dbContext.Items.ToPagedResponse(Request(pageNumber: 0, pageSize: int.MaxValue), maxPageSize: 2);

        response.Items.Select(i => i.Name).ShouldBe([FirstItem, SecondItem]);
        (response.PageNumber, response.PageSize).ShouldBe((1, 2));
    }

    [Test]
    public void SynchronousPagedResponseOffsetsByClampedPageSize()
    {
        var response = _dbContext.Items.ToPagedResponse(Request(pageNumber: 2, pageSize: 3), maxPageSize: 2);

        response.Items.Select(i => i.Name).ShouldBe([ThirdItem]);
        (response.PageNumber, response.PageSize, response.TotalCount).ShouldBe((2, 2, 3));
    }

    [Test]
    public void MaxPageSizeBelowOneIsRejected() =>
        Should.Throw<ArgumentOutOfRangeException>(() => _dbContext.Items.ToPagedResponse(Request(pageNumber: 1, pageSize: 20), maxPageSize: 0));

    [Test]
    public async Task UnpagedResponseReturnsAllItemsAsOnePage()
    {
        var response = await _dbContext.Items.ToUnpagedResponseAsync();

        response.Items.Select(i => i.Name).ShouldBe([FirstItem, SecondItem, ThirdItem], ignoreOrder: true);
        (response.PageNumber, response.PageSize, response.TotalCount).ShouldBe((1, 3, 3));
    }

    private static PagedRequest<PagingItem> Request(int pageNumber, int pageSize) =>
        new() { PageNumber = pageNumber, PageSize = pageSize, SortBy = nameof(PagingItem.Name), SortDirection = "asc" };

    internal sealed class PagingDbContext(DbContextOptions<PagingDbContext> options) : DbContext(options)
    {
        public DbSet<PagingItem> Items => Set<PagingItem>();
    }

    internal sealed class PagingItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
