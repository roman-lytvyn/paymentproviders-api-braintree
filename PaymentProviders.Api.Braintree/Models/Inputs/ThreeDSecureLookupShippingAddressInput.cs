using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureLookupShippingAddressInput</c> input.</summary>
public class ThreeDSecureLookupShippingAddressInput
{
	[JsonProperty("givenName")]
	public string? GivenName { get; set; }

	[JsonProperty("surname")]
	public string? Surname { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("line1")]
	public string? Line1 { get; set; }

	[JsonProperty("line2")]
	public string? Line2 { get; set; }

	[JsonProperty("line3")]
	public string? Line3 { get; set; }

	[JsonProperty("locality")]
	public string? Locality { get; set; }

	[JsonProperty("region")]
	public string? Region { get; set; }

	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }

	[JsonProperty("postalCode")]
	public string? PostalCode { get; set; }
}
