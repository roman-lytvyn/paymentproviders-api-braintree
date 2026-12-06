using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdatePayPalOneTimePaymentInput</c> input.</summary>
public class UpdatePayPalOneTimePaymentInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmountInput? Amount { get; set; }

	[JsonProperty("amountBreakdown")]
	public PayPalAmountBreakDownInput? AmountBreakdown { get; set; }

	[JsonProperty("lineItems")]
	public List<PayPalLineItemInput>? LineItems { get; set; }

	[JsonProperty("shippingOptions")]
	public List<PayPalShippingOptionInput>? ShippingOptions { get; set; }

	[JsonProperty("shippingAddress")]
	public AddressInput? ShippingAddress { get; set; }

	[JsonProperty("customField")]
	public string? CustomField { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("payeeEmail")]
	public string? PayeeEmail { get; set; }
}
