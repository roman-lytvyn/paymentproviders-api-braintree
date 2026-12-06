using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionInstallment</c> type.</summary>
public class TransactionInstallment
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("projectedDisbursementDate")]
	public string? ProjectedDisbursementDate { get; set; }

	[JsonProperty("actualDisbursementDate")]
	public string? ActualDisbursementDate { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("adjustments")]
	public List<TransactionInstallmentAdjustment>? Adjustments { get; set; }
}
