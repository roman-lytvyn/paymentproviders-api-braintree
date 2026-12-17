using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Refund</c> type.</summary>
public class Refund
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmount? Amount { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("processorAuthorizationResponse")]
	public TransactionAuthorizationProcessorResponse? ProcessorAuthorizationResponse { get; set; }

	[JsonProperty("statusHistory")]
	public List<PaymentStatusEvent>? StatusHistory { get; set; }

	[JsonProperty("details")]
	public RefundPaymentMethodDetails? Details { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("source")]
	public string? Source { get; set; }

	[JsonProperty("refundedTransaction")]
	public Transaction? RefundedTransaction { get; set; }

	[JsonProperty("paymentMethodSnapshot")]
	public PaymentMethodSnapshot? PaymentMethodSnapshot { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }

	[JsonProperty("customer")]
	public Customer? Customer { get; set; }

	[JsonProperty("surchargeAmount")]
	public string? SurchargeAmount { get; set; }

	[JsonProperty("lineItems")]
	public List<TransactionLineItem>? LineItems { get; set; }

	[JsonProperty("customFields")]
	public List<CustomField>? CustomFields { get; set; }

	[JsonProperty("descriptor")]
	public TransactionDescriptor? Descriptor { get; set; }

	[JsonProperty("disbursementDetails")]
	public DisbursementDetails? DisbursementDetails { get; set; }

	[JsonProperty("paymentInitiatedAt")]
	public string? PaymentInitiatedAt { get; set; }

	[JsonProperty("merchantId")]
	public string? MerchantId { get; set; }
}
