using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentMethodConnection</c> type.</summary>
public class PaymentMethodConnection
{
	[JsonProperty("edges")]
	public List<PaymentMethodConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
