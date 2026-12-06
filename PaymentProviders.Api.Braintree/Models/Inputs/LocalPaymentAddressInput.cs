using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LocalPaymentAddressInput</c> input.</summary>
public class LocalPaymentAddressInput
{
	[JsonProperty("streetAddress")]
	public string? StreetAddress { get; set; }

	[JsonProperty("extendedAddress")]
	public string? ExtendedAddress { get; set; }

	[JsonProperty("locality")]
	public string? Locality { get; set; }

	[JsonProperty("region")]
	public string? Region { get; set; }

	[JsonProperty("postalCode")]
	public string? PostalCode { get; set; }

	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }
}
