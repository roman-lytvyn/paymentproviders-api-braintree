using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Address</c> type.</summary>
public class Address
{
	[JsonProperty("company")]
	public string? Company { get; set; }

	[JsonProperty("addressLine1")]
	public string? AddressLine1 { get; set; }

	[JsonProperty("addressLine2")]
	public string? AddressLine2 { get; set; }

	[JsonProperty("fullName")]
	public string? FullName { get; set; }

	[JsonProperty("adminArea2")]
	public string? AdminArea2 { get; set; }

	[JsonProperty("adminArea1")]
	public string? AdminArea1 { get; set; }

	[JsonProperty("postalCode")]
	public string? PostalCode { get; set; }

	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }

	[JsonProperty("phone")]
	public Phone? Phone { get; set; }
}
