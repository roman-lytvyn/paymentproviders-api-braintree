using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SubMerchantDetailsInput</c> input.</summary>
public class SubMerchantDetailsInput
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legalName")]
	public string? LegalName { get; set; }

	[JsonProperty("taxId")]
	public string? TaxId { get; set; }

	[JsonProperty("address")]
	public AddressInput? Address { get; set; }
}
