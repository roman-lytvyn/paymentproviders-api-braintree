using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UsBankAccountBillingAddressInput</c> input.</summary>
public class UsBankAccountBillingAddressInput
{
	[JsonProperty("streetAddress")]
	public string? StreetAddress { get; set; }

	[JsonProperty("extendedAddress")]
	public string? ExtendedAddress { get; set; }

	[JsonProperty("city")]
	public string? City { get; set; }

	[JsonProperty("state")]
	public string? State { get; set; }

	[JsonProperty("zipCode")]
	public string? ZipCode { get; set; }
}
