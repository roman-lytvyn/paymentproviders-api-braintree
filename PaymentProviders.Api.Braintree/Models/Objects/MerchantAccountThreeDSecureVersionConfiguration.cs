using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MerchantAccountThreeDSecureVersionConfiguration</c> type.</summary>
public class MerchantAccountThreeDSecureVersionConfiguration
{
	[JsonProperty("supportedCardBrands")]
	public List<string>? SupportedCardBrands { get; set; }
}
