using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionTrialInput</c> input.</summary>
public class RecurringBillingSubscriptionTrialInput
{
	[JsonProperty("duration")]
	public long? Duration { get; set; }

	[JsonProperty("durationUnit")]
	public string? DurationUnit { get; set; }
}
