using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionTrial</c> type.</summary>
public class RecurringBillingSubscriptionTrial
{
	[JsonProperty("duration")]
	public long? Duration { get; set; }

	[JsonProperty("durationUnit")]
	public string? DurationUnit { get; set; }
}
