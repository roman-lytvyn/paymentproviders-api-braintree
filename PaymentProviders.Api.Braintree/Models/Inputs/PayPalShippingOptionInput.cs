using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalShippingOptionInput</c> input.</summary>
public class PayPalShippingOptionInput
{
	[JsonProperty("amount")]
	public MonetaryAmountInput? Amount { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("selected")]
	public bool? Selected { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }
}
