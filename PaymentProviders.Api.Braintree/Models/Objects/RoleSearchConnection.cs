using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RoleSearchConnection</c> type.</summary>
public class RoleSearchConnection
{
	[JsonProperty("edges")]
	public List<RoleConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
