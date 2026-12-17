using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeConnection</c> type.</summary>
public class DisputeConnection
{
	[JsonProperty("edges")]
	public List<DisputeConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
