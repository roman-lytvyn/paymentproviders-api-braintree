using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocationAddressSearchInput</c> input.</summary>
public class InStoreLocationAddressSearchInput
{
	[JsonProperty("streetAddress")]
	public SearchTextValueInput? StreetAddress { get; set; }

	[JsonProperty("extendedAddress")]
	public SearchTextValueInput? ExtendedAddress { get; set; }

	[JsonProperty("locality")]
	public SearchTextValueInput? Locality { get; set; }

	[JsonProperty("region")]
	public SearchTextValueInput? Region { get; set; }

	[JsonProperty("postalCode")]
	public SearchTextValueInput? PostalCode { get; set; }
}
