using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionInstallmentAdjustment</c> type.</summary>
public class TransactionInstallmentAdjustment
{
	[JsonProperty("projectedDisbursementDate")]
	public string? ProjectedDisbursementDate { get; set; }

	[JsonProperty("actualDisbursementDate")]
	public string? ActualDisbursementDate { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }
}
