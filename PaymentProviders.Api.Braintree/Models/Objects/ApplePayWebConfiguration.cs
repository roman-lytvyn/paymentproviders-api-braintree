using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ApplePayWebConfiguration</c> type.</summary>
public class ApplePayWebConfiguration
{
	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }

	[JsonProperty("currencyCode")]
	public string? CurrencyCode { get; set; }

	[JsonProperty("merchantIdentifier")]
	public string? MerchantIdentifier { get; set; }

	[JsonProperty("supportedCardBrands")]
	public List<string>? SupportedCardBrands { get; set; }
}
