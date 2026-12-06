using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UnionPayConfiguration</c> type.</summary>
public class UnionPayConfiguration
{
	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }
}
