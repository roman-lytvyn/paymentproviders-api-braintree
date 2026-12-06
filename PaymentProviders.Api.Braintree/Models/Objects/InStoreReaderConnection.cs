using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReaderConnection</c> type.</summary>
public class InStoreReaderConnection
{
	[JsonProperty("edges")]
	public List<InStoreReaderConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
