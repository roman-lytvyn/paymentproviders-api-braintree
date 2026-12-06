using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionSearchInput</c> input.</summary>
public class RecurringBillingSubscriptionSearchInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("planId")]
	public SearchTextValueInput? PlanId { get; set; }

	[JsonProperty("status")]
	public List<string>? Status { get; set; }

	[JsonProperty("merchantAccountId")]
	public SearchValueInput? MerchantAccountId { get; set; }

	[JsonProperty("inTrialPeriod")]
	public bool? InTrialPeriod { get; set; }

	[JsonProperty("transactionId")]
	public SearchTextInput? TransactionId { get; set; }

	[JsonProperty("createdAt")]
	public SearchTimestampInput? CreatedAt { get; set; }

	[JsonProperty("price")]
	public SearchRangeInput? Price { get; set; }

	[JsonProperty("daysPastDue")]
	public SearchRangeInput? DaysPastDue { get; set; }

	[JsonProperty("billingCyclesRemaining")]
	public SearchRangeInput? BillingCyclesRemaining { get; set; }

	[JsonProperty("nextBillingDate")]
	public SearchDateInput? NextBillingDate { get; set; }
}
