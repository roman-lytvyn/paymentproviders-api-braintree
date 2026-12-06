using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionProcessingOverridesInput</c> input.</summary>
public class TransactionProcessingOverridesInput
{
	[JsonProperty("customerEmail")]
	public string? CustomerEmail { get; set; }

	[JsonProperty("customerFirstName")]
	public string? CustomerFirstName { get; set; }

	[JsonProperty("customerLastName")]
	public string? CustomerLastName { get; set; }

	[JsonProperty("customerTaxIdentifier")]
	public string? CustomerTaxIdentifier { get; set; }
}
