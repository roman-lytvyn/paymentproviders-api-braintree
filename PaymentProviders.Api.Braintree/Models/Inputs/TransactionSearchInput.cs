using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionSearchInput</c> input.</summary>
public class TransactionSearchInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("status")]
	public SearchTransactionStatusInput? Status { get; set; }

	[JsonProperty("statusTransition")]
	public SearchTransactionStatusTransitionInput? StatusTransition { get; set; }

	[JsonProperty("createdAt")]
	public SearchTimestampInput? CreatedAt { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmountSearchInput? Amount { get; set; }

	[JsonProperty("orderId")]
	public SearchTextInput? OrderId { get; set; }

	[JsonProperty("merchantAccountId")]
	public SearchPaymentMerchantAccountIdInput? MerchantAccountId { get; set; }

	[JsonProperty("customer")]
	public SearchPaymentCustomerInput? Customer { get; set; }

	[JsonProperty("paymentMethodSnapshotType")]
	public SearchPaymentMethodSnapshotTypeInput? PaymentMethodSnapshotType { get; set; }

	[JsonProperty("disbursementDate")]
	public SearchDateInput? DisbursementDate { get; set; }

	[JsonProperty("source")]
	public SearchTransactionSourceInput? Source { get; set; }

	[JsonProperty("settlementBatchId")]
	public SearchTextInput? SettlementBatchId { get; set; }

	[JsonProperty("paymentMethod")]
	public SearchPaymentPaymentMethodInput? PaymentMethod { get; set; }

	[JsonProperty("facilitatorOAuthApplicationClientId")]
	public SearchValueInput? FacilitatorOAuthApplicationClientId { get; set; }

	[JsonProperty("userId")]
	public SearchValueInput? UserId { get; set; }

	[JsonProperty("storeId")]
	public SearchValueInput? StoreId { get; set; }

	[JsonProperty("readerId")]
	public SearchValueInput? ReaderId { get; set; }

	[JsonProperty("shippingAddress")]
	public SearchAddressInput? ShippingAddress { get; set; }

	[JsonProperty("billingAddress")]
	public SearchAddressInput? BillingAddress { get; set; }

	[JsonProperty("disputeReceivedDate")]
	public SearchDateInput? DisputeReceivedDate { get; set; }

	[JsonProperty("processorAuthorizationId")]
	public SearchTextInput? ProcessorAuthorizationId { get; set; }

	[JsonProperty("partiallyAuthorized")]
	public bool? PartiallyAuthorized { get; set; }

	[JsonProperty("processingMode")]
	public SearchProcessingModeInput? ProcessingMode { get; set; }

	[JsonProperty("achType")]
	public SearchACHTypeInput? AchType { get; set; }
}
