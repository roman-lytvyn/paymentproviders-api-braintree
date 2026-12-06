using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomerConnection</c> type.</summary>
public class CustomerConnection
{
	[JsonProperty("edges")]
	public List<CustomerConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
