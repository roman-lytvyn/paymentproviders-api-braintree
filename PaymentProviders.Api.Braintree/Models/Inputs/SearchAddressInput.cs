using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SearchAddressInput</c> input.</summary>
public class SearchAddressInput
{
	[JsonProperty("company")]
	public SearchTextInput? Company { get; set; }

	[JsonProperty("addressLine1")]
	public SearchTextInput? AddressLine1 { get; set; }

	[JsonProperty("addressLine2")]
	public SearchTextInput? AddressLine2 { get; set; }

	[JsonProperty("firstName")]
	public SearchTextInput? FirstName { get; set; }

	[JsonProperty("lastName")]
	public SearchTextInput? LastName { get; set; }

	[JsonProperty("adminArea1")]
	public SearchTextInput? AdminArea1 { get; set; }

	[JsonProperty("adminArea2")]
	public SearchTextInput? AdminArea2 { get; set; }

	[JsonProperty("postalCode")]
	public SearchTextInput? PostalCode { get; set; }

	[JsonProperty("countryName")]
	public SearchTextInput? CountryName { get; set; }
}
