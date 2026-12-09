using SFA.DAS.FAA.Web.Extensions;

namespace SFA.DAS.FAA.Web.UnitTests.Extensions;

[TestFixture]
internal class UrlExtensionsTests
{
    [Test]
    [MoqInlineAutoData(null, false)]
    [MoqInlineAutoData("", false)]
    [MoqInlineAutoData(" ", false)]
    [MoqInlineAutoData("http://www.example.com", false)]
    [MoqInlineAutoData("https://www.example.com", false)]
    [MoqInlineAutoData("//www.example.com", false)]
    [MoqInlineAutoData("/\\www.example.com", false)]
    [MoqInlineAutoData("/\t/hackz.com", false)]
    [MoqInlineAutoData("http://hackz.example.com", false)]
    [MoqInlineAutoData("https://hackz.example.com", false)]
    [MoqInlineAutoData("javascript:alert(1)", false)]
    [MoqInlineAutoData("/valid-path", true)]
    [MoqInlineAutoData("/valid-path?query=string", true)]
    [MoqInlineAutoData("/apprenticeship/VAC123", true)]
    public void IsSafeReturnUrl_ReturnsExpectedResult(string url, bool expected)
    {
        var result = UrlExtensions.IsSafeReturnUrl(url);
        result.Should().Be(expected);
    }
}