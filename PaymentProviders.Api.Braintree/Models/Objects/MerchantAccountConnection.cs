using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MerchantAccountConnection</c> type.</summary>
public class MerchantAccountConnection
{
	[JsonProperty("edges")]
	public List<MerchantAccountConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
