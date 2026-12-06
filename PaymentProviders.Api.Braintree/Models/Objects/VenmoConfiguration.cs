using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoConfiguration</c> type.</summary>
public class VenmoConfiguration
{
	[JsonProperty("merchantId")]
	public string? MerchantId { get; set; }

	[JsonProperty("accessToken")]
	public string? AccessToken { get; set; }

	[JsonProperty("environment")]
	public string? Environment { get; set; }

	[JsonProperty("enrichedCustomerDataEnabled")]
	public bool? EnrichedCustomerDataEnabled { get; set; }
}
