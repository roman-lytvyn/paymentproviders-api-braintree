using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerificationConnection</c> type.</summary>
public class VerificationConnection
{
	[JsonProperty("edges")]
	public List<VerificationConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
