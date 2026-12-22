using Enigmatry.Entry.Core.Paging;
using FluentValidation.TestHelper;
using NUnit.Framework;

namespace Enigmatry.Entry.Core.Tests.Paging;

[Category("unit")]
internal sealed class PagedRequestValidatorFixture
{
    private readonly PagedRequestValidator<PagedRequest<string>, string> _validator = new();

    [TestCase(1)]
    [TestCase(2)]
    public void PageNumberFromOneIsValid(int pageNumber) =>
        _validator.TestValidate(new PagedRequest<string> { PageNumber = pageNumber })
            .ShouldNotHaveValidationErrorFor(x => x.PageNumber);

    [TestCase(0)]
    [TestCase(int.MinValue)]
    public void PageNumberBelowOneIsInvalid(int pageNumber) =>
        _validator.TestValidate(new PagedRequest<string> { PageNumber = pageNumber })
            .ShouldHaveValidationErrorFor(x => x.PageNumber);
}
