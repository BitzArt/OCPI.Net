using BitzArt.Pagination;
using Microsoft.AspNetCore.Http;
using System.Web;

namespace OCPI.Services;

internal class PageResponseService(IHttpContextAccessor httpContextAccessor, OcpiOptions options)
{
    private readonly HttpContext _httpContext = httpContextAccessor.HttpContext!;

    public void ConfigureResponse<TData, TRequest>(PageResult<TData, TRequest> pageResult)
        where TRequest : OcpiPageRequest
    {
        if (_httpContext is null) return;

        _httpContext.Response.Headers.Append("X-Total-Count", pageResult.Total.ToString());

        var maxLimit = _httpContext.Items["OcpiRequestMaxLimitValue"]
            ?? throw new Exception("Unable to find MaxLimit value for this request. Make sure SetMaxLimit is used in a controller method.");
        _httpContext.Response.Headers.Append("X-Limit", maxLimit.ToString());

        var request = _httpContext.Request;
        var currentUrl = new Uri($"{options.BaseServiceUrl}{request.Path}{request.QueryString}");
        var nextUrl = BuildNextPageLink(currentUrl, pageResult);
        if (nextUrl is not null)
            _httpContext.Response.Headers.Append("Link", $"<{nextUrl}>; rel=\"next\"");
    }

    internal static string? BuildNextPageLink<TData, TRequest>(
        Uri currentUrl, PageResult<TData, TRequest> pageResult)
        where TRequest : OcpiPageRequest
    {
        var fetched = (pageResult.Request!.Offset ?? 0) + pageResult.Count!.Value;
        var limit = pageResult.Request!.Limit!.Value;
        var total = pageResult.Total!.Value;

        // No next link for an empty or final page.
        if (pageResult.Count == 0 || fetched >= total) return null;

        var query = HttpUtility.ParseQueryString(currentUrl.Query);
        query["offset"] = fetched.ToString();

        var entriesLeft = total - fetched;
        var nextLimit = entriesLeft > limit ? limit : entriesLeft;
        query["limit"] = nextLimit.ToString();

        return $"{currentUrl.GetLeftPart(UriPartial.Path)}?{query}";
    }
}
