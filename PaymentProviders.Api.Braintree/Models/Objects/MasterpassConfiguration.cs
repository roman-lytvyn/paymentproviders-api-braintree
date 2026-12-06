using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>MasterpassConfiguration</c> type.</summary>
public class MasterpassConfiguration
{
	[JsonProperty("merchantCheckoutId")]
	public string? MerchantCheckoutId { get; set; }

	[JsonProperty("supportedCardBrands")]
	public List<string>? SupportedCardBrands { get; set; }
}
