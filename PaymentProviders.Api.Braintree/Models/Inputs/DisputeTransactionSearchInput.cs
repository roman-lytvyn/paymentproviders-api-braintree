using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeTransactionSearchInput</c> input.</summary>
public class DisputeTransactionSearchInput
{
	[JsonProperty("transactionId")]
	public SearchValueInput? TransactionId { get; set; }

	[JsonProperty("customerId")]
	public SearchValueInput? CustomerId { get; set; }

	[JsonProperty("transactionSource")]
	public SearchTransactionSourceInput? TransactionSource { get; set; }

	[JsonProperty("paymentMethodSnapshotType")]
	public SearchPaymentMethodSnapshotTypeInput? PaymentMethodSnapshotType { get; set; }

	[JsonProperty("facilitatorOAuthApplicationClientId")]
	public SearchValueInput? FacilitatorOAuthApplicationClientId { get; set; }

	[JsonProperty("disbursementDate")]
	public SearchDateInput? DisbursementDate { get; set; }

	[JsonProperty("merchantAccountId")]
	public SearchDisputeMerchantAccountIdInput? MerchantAccountId { get; set; }
}
