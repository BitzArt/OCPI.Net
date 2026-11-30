using OCPI.Services;

namespace OCPI.Tests;

public class PageResponseServiceTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(25, 25)]
    [InlineData(50, 25)]
    public void BuildNextPageLink_EmptyOrFinalPage_ReturnsNull(int offset, int limit)
    {
        // Arrange
        var currentUrl = new Uri("https://example.test/locations");
        var request = new OcpiPageRequest { Offset = offset, Limit = limit };
        var page = Enumerable.Range(1, 40).ToPage(request);

        // Act
        var link = PageResponseService.BuildNextPageLink(currentUrl, page);

        // Assert
        Assert.Null(link);
    }

    [Fact]
    public void BuildNextPageLink_OffsetOmitted_LinksToRemainingItems()
    {
        // Arrange
        var currentUrl = new Uri("https://example.test/locations");
        var request = new OcpiPageRequest { Limit = 25 };
        var page = Enumerable.Range(1, 40).ToPage(request);

        // Act
        var link = PageResponseService.BuildNextPageLink(currentUrl, page);

        // Assert
        Assert.Equal("https://example.test/locations?offset=25&limit=15", link);
    }
}
