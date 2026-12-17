using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionTimeline</c> type.</summary>
public class RecurringBillingSubscriptionTimeline
{
	[JsonProperty("firstBillingDate")]
	public string? FirstBillingDate { get; set; }

	[JsonProperty("nextBillingDate")]
	public string? NextBillingDate { get; set; }

	[JsonProperty("billingPeriodStartDate")]
	public string? BillingPeriodStartDate { get; set; }

	[JsonProperty("billingPeriodEndDate")]
	public string? BillingPeriodEndDate { get; set; }

	[JsonProperty("paidThroughDate")]
	public string? PaidThroughDate { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updatedAt")]
	public string? UpdatedAt { get; set; }
}
