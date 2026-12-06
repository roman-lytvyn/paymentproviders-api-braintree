using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>BusinessAccountCreationRequestConnection</c> type.</summary>
public class BusinessAccountCreationRequestConnection
{
	[JsonProperty("edges")]
	public List<BusinessAccountCreationRequestConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
