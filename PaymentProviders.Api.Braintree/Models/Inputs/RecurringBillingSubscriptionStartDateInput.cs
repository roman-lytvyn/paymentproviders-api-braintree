using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionStartDateInput</c> input.</summary>
public class RecurringBillingSubscriptionStartDateInput
{
	[JsonProperty("firstBillingDate")]
	public string? FirstBillingDate { get; set; }

	[JsonProperty("billingDayOfMonth")]
	public long? BillingDayOfMonth { get; set; }

	[JsonProperty("trial")]
	public RecurringBillingSubscriptionTrialInput? Trial { get; set; }
}
