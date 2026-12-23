using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.UsaSpending.OpenApiClient.Tests;

public sealed class UsaSpendingOpenApiClientTests
{
    [Test]
    public async Task BuildsDocumentedRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new UsaSpendingOpenApiClient(adapter);
        var request = client.Api.V2.Search.Spending_by_award.EmptyPathSegment.ToPostRequestInformation(new Models.SearchSpendingByAwardRequest());
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.usaspending.gov/api/v2/search/spending_by_award/");
    }
}


