using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CustomerTaxIdentifierInput</c> input.</summary>
public class CustomerTaxIdentifierInput
{
	[JsonProperty("identifier")]
	public string? Identifier { get; set; }

	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }
}
