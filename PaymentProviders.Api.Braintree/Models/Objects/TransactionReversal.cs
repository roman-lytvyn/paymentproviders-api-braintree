using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionReversal</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class TransactionReversal
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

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

	[JsonProperty("initialRequestedAuthorizationAmount")]
	public MonetaryAmount? InitialRequestedAuthorizationAmount { get; set; }

	[JsonProperty("merchantName")]
	public string? MerchantName { get; set; }

	[JsonProperty("merchantAddress")]
	public Address? MerchantAddress { get; set; }

	[JsonProperty("purchaseOrderNumber")]
	public string? PurchaseOrderNumber { get; set; }

	[JsonProperty("processorSettlementResponse")]
	public TransactionSettlementProcessorResponse? ProcessorSettlementResponse { get; set; }

	[JsonProperty("riskData")]
	public RiskData? RiskData { get; set; }

	[JsonProperty("channel")]
	public string? Channel { get; set; }

	[JsonProperty("shipping")]
	public TransactionShipping? Shipping { get; set; }

	[JsonProperty("tax")]
	public TransactionTaxInformation? Tax { get; set; }

	[JsonProperty("scaExemptionRequested")]
	public string? ScaExemptionRequested { get; set; }

	[JsonProperty("discountAmount")]
	public string? DiscountAmount { get; set; }

	[JsonProperty("refunds")]
	public List<Refund>? Refunds { get; set; }

	[JsonProperty("partialCaptureDetails")]
	public PartialCaptureDetails? PartialCaptureDetails { get; set; }

	[JsonProperty("disputes")]
	public List<Dispute>? Disputes { get; set; }

	[JsonProperty("facilitatorDetails")]
	public FacilitatorDetails? FacilitatorDetails { get; set; }

	[JsonProperty("billingAddress")]
	public Address? BillingAddress { get; set; }

	[JsonProperty("authorizationAdjustments")]
	public List<AuthorizationAdjustment>? AuthorizationAdjustments { get; set; }

	[JsonProperty("retried")]
	public bool? Retried { get; set; }

	[JsonProperty("retriedParentTransaction")]
	public Transaction? RetriedParentTransaction { get; set; }

	[JsonProperty("retriedTransactions")]
	public List<Transaction>? RetriedTransactions { get; set; }

	[JsonProperty("upcomingRetryDate")]
	public string? UpcomingRetryDate { get; set; }

	[JsonProperty("installmentDetails")]
	public TransactionInstallmentDetails? InstallmentDetails { get; set; }

	[JsonProperty("processingMode")]
	public string? ProcessingMode { get; set; }

	[JsonProperty("partiallyAuthorized")]
	public bool? PartiallyAuthorized { get; set; }
}
