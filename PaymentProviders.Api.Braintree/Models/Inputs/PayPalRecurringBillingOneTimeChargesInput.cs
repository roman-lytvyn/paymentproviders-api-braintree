using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalRecurringBillingOneTimeChargesInput</c> input.</summary>
public class PayPalRecurringBillingOneTimeChargesInput
{
	[JsonProperty("oneTimeFeeAmount")]
	public string? OneTimeFeeAmount { get; set; }

	[JsonProperty("shippingAmount")]
	public string? ShippingAmount { get; set; }
}
