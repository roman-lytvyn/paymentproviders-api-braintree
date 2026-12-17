using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionInstallmentDetails</c> type.</summary>
public class TransactionInstallmentDetails
{
	[JsonProperty("count")]
	public string? Count { get; set; }

	[JsonProperty("installments")]
	public List<TransactionInstallment>? Installments { get; set; }
}
