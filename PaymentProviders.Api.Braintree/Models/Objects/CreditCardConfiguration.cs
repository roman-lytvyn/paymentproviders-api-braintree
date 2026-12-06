using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreditCardConfiguration</c> type.</summary>
public class CreditCardConfiguration
{
	[JsonProperty("supportedCardBrands")]
	public List<string>? SupportedCardBrands { get; set; }

	[JsonProperty("challenges")]
	public List<string>? Challenges { get; set; }

	[JsonProperty("threeDSecure")]
	public ThreeDSecureConfiguration? ThreeDSecure { get; set; }

	[JsonProperty("fraudDataCollectionEnabled")]
	public bool? FraudDataCollectionEnabled { get; set; }
}
