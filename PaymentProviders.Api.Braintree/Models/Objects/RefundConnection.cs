using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundConnection</c> type.</summary>
public class RefundConnection
{
	[JsonProperty("edges")]
	public List<RefundConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
