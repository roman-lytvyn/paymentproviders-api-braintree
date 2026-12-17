using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>FraudProviderConfiguration</c> type.</summary>
public class FraudProviderConfiguration
{
	[JsonProperty("merchantId")]
	public string? MerchantId { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }
}
