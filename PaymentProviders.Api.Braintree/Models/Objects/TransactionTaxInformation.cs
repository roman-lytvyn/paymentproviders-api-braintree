using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionTaxInformation</c> type.</summary>
public class TransactionTaxInformation
{
	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("taxExempt")]
	public bool? TaxExempt { get; set; }
}
