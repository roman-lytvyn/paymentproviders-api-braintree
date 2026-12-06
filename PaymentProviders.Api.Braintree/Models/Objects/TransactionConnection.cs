using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionConnection</c> type.</summary>
public class TransactionConnection
{
	[JsonProperty("edges")]
	public List<TransactionConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
