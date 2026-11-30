using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OCPI.Tests;

public class OcpiControllerBaseTests
{
    [Theory]
    [InlineData(10, 25, 10)]
    [InlineData(25, 25, 25)]
    [InlineData(30, 25, 25)]
    [InlineData(null, 1, 1)]
    [InlineData(null, 25, 25)]
    [InlineData(null, 200, 200)]
    public void SetMaxLimit_ForRequestedLimit_AppliesEndpointCap(
        int? requestedLimit, int max, int expectedLimit)
    {
        // Arrange
        var controller = new TestController
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
        var request = new OcpiPageRequest { Limit = requestedLimit };

        // Act
        controller.SetMaxLimit(request, max);

        // Assert
        Assert.Equal(expectedLimit, request.Limit);
    }

    private sealed class TestController : OcpiControllerBase { }
}
