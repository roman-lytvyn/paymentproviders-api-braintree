using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalRecurringBillingProductInput</c> input.</summary>
public class PayPalRecurringBillingProductInput
{
	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("quantity")]
	public long? Quantity { get; set; }

	[JsonProperty("price")]
	public string? Price { get; set; }
}
