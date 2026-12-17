using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocationConnection</c> type.</summary>
public class InStoreLocationConnection
{
	[JsonProperty("edges")]
	public List<InStoreLocationConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
