using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentConnection</c> type.</summary>
public class PaymentConnection
{
	[JsonProperty("edges")]
	public List<PaymentConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
