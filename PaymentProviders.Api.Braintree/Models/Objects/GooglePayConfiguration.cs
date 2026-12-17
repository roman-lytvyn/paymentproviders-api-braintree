using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>GooglePayConfiguration</c> type.</summary>
public class GooglePayConfiguration
{
	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }

	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("environment")]
	public string? Environment { get; set; }

	[JsonProperty("paypalClientId")]
	public string? PaypalClientId { get; set; }

	[JsonProperty("supportedCardBrands")]
	public List<string>? SupportedCardBrands { get; set; }
}
