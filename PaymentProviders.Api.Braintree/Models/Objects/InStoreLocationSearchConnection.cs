using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocationSearchConnection</c> type.</summary>
public class InStoreLocationSearchConnection
{
	[JsonProperty("edges")]
	public List<InStoreLocationConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
