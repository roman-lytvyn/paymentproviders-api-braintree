using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalRecurringBillingFrequencyIntervalInput</c> input.</summary>
public class PayPalRecurringBillingFrequencyIntervalInput
{
	[JsonProperty("billingFrequencyUnit")]
	public string? BillingFrequencyUnit { get; set; }

	[JsonProperty("billingFrequency")]
	public long? BillingFrequency { get; set; }
}
