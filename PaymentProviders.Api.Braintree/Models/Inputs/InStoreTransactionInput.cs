using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreTransactionInput</c> input.</summary>
public class InStoreTransactionInput
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("customFields")]
	public List<CustomFieldInput>? CustomFields { get; set; }

	[JsonProperty("descriptor")]
	public TransactionDescriptorInput? Descriptor { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("vaultPaymentMethodAfterTransacting")]
	public VaultInStorePaymentMethodAfterTransactingInput? VaultPaymentMethodAfterTransacting { get; set; }

	[JsonProperty("channel")]
	public string? Channel { get; set; }

	[JsonProperty("purchaseOrderNumber")]
	public string? PurchaseOrderNumber { get; set; }

	[JsonProperty("tax")]
	public TransactionTaxInput? Tax { get; set; }

	[JsonProperty("shipping")]
	public TransactionShippingInput? Shipping { get; set; }

	[JsonProperty("discountAmount")]
	public string? DiscountAmount { get; set; }

	[JsonProperty("lineItems")]
	public List<TransactionLineItemInput>? LineItems { get; set; }

	[JsonProperty("industry")]
	public TransactionIndustryInput? Industry { get; set; }

	[JsonProperty("acceptPartialAuthorization")]
	public bool? AcceptPartialAuthorization { get; set; }
}
