using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionInput</c> input.</summary>
public class TransactionInput
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("exchangeRateQuoteId")]
	public string? ExchangeRateQuoteId { get; set; }

	[JsonProperty("purchaseOrderNumber")]
	public string? PurchaseOrderNumber { get; set; }

	[JsonProperty("riskData")]
	public RiskDataInput? RiskData { get; set; }

	[JsonProperty("customFields")]
	public List<CustomFieldInput>? CustomFields { get; set; }

	[JsonProperty("descriptor")]
	public TransactionDescriptorInput? Descriptor { get; set; }

	[JsonProperty("paymentInitiator")]
	public string? PaymentInitiator { get; set; }

	[JsonProperty("channel")]
	public string? Channel { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("shipping")]
	public TransactionShippingInput? Shipping { get; set; }

	[JsonProperty("tax")]
	public TransactionTaxInput? Tax { get; set; }

	[JsonProperty("discountAmount")]
	public string? DiscountAmount { get; set; }

	[JsonProperty("surchargeAmount")]
	public string? SurchargeAmount { get; set; }

	[JsonProperty("lineItems")]
	public List<TransactionLineItemInput>? LineItems { get; set; }

	[JsonProperty("vaultPaymentMethodAfterTransacting")]
	public VaultPaymentMethodAfterTransactingInput? VaultPaymentMethodAfterTransacting { get; set; }

	[JsonProperty("customerDetails")]
	public TransactionCustomerDetailsInput? CustomerDetails { get; set; }

	[JsonProperty("processingOverrides")]
	public TransactionProcessingOverridesInput? ProcessingOverrides { get; set; }

	[JsonProperty("industry")]
	public TransactionIndustryInput? Industry { get; set; }

	[JsonProperty("acceptPartialAuthorization")]
	public bool? AcceptPartialAuthorization { get; set; }

	[JsonProperty("paymentFacilitator")]
	public PaymentFacilitatorInput? PaymentFacilitator { get; set; }

	[JsonProperty("merchantCategoryCode")]
	public string? MerchantCategoryCode { get; set; }
}
