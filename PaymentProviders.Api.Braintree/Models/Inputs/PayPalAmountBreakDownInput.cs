using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalAmountBreakDownInput</c> input.</summary>
public class PayPalAmountBreakDownInput
{
	[JsonProperty("itemTotal")]
	public string? ItemTotal { get; set; }

	[JsonProperty("shipping")]
	public string? Shipping { get; set; }

	[JsonProperty("handling")]
	public string? Handling { get; set; }

	[JsonProperty("taxTotal")]
	public string? TaxTotal { get; set; }

	[JsonProperty("insurance")]
	public string? Insurance { get; set; }

	[JsonProperty("shippingDiscount")]
	public string? ShippingDiscount { get; set; }

	[JsonProperty("discount")]
	public string? Discount { get; set; }
}
