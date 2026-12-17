using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionTaxInput</c> input.</summary>
public class TransactionTaxInput
{
	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("taxExempt")]
	public bool? TaxExempt { get; set; }
}
