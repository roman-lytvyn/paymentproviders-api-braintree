using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AddressInput</c> input.</summary>
public class AddressInput
{
	[JsonProperty("company")]
	public string? Company { get; set; }

	[JsonProperty("streetAddress")]
	public string? StreetAddress { get; set; }

	[JsonProperty("addressLine1")]
	public string? AddressLine1 { get; set; }

	[JsonProperty("extendedAddress")]
	public string? ExtendedAddress { get; set; }

	[JsonProperty("addressLine2")]
	public string? AddressLine2 { get; set; }

	[JsonProperty("firstName")]
	public string? FirstName { get; set; }

	[JsonProperty("lastName")]
	public string? LastName { get; set; }

	[JsonProperty("locality")]
	public string? Locality { get; set; }

	[JsonProperty("adminArea2")]
	public string? AdminArea2 { get; set; }

	[JsonProperty("region")]
	public string? Region { get; set; }

	[JsonProperty("adminArea1")]
	public string? AdminArea1 { get; set; }

	[JsonProperty("postalCode")]
	public string? PostalCode { get; set; }

	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }

	[JsonProperty("phone")]
	public PhoneInput? Phone { get; set; }
}
