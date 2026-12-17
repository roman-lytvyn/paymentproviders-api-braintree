using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CaptureTransactionOptionsInput</c> input.</summary>
public class CaptureTransactionOptionsInput
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("descriptor")]
	public TransactionDescriptorInput? Descriptor { get; set; }

	[JsonProperty("discountAmount")]
	public string? DiscountAmount { get; set; }

	[JsonProperty("lineItems")]
	public List<TransactionLineItemInput>? LineItems { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("purchaseOrderNumber")]
	public string? PurchaseOrderNumber { get; set; }

	[JsonProperty("shipping")]
	public TransactionShippingInput? Shipping { get; set; }

	[JsonProperty("tax")]
	public TransactionTaxInput? Tax { get; set; }

	[JsonProperty("industry")]
	public TransactionIndustryInput? Industry { get; set; }
}
