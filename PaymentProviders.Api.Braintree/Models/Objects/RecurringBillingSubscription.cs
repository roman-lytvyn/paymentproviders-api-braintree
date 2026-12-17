using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscription</c> type.</summary>
public class RecurringBillingSubscription
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("payPalDescription")]
	public string? PayPalDescription { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("price")]
	public string? Price { get; set; }

	[JsonProperty("balance")]
	public string? Balance { get; set; }

	[JsonProperty("billingDayOfMonth")]
	public long? BillingDayOfMonth { get; set; }

	[JsonProperty("currentBillingCycle")]
	public long? CurrentBillingCycle { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("failureCount")]
	public long? FailureCount { get; set; }

	[JsonProperty("daysPastDue")]
	public long? DaysPastDue { get; set; }

	[JsonProperty("timeline")]
	public RecurringBillingSubscriptionTimeline? Timeline { get; set; }

	[JsonProperty("nextBillingPeriodAmount")]
	public string? NextBillingPeriodAmount { get; set; }

	[JsonProperty("trial")]
	public RecurringBillingSubscriptionTrial? Trial { get; set; }

	[JsonProperty("descriptor")]
	public RecurringBillingSubscriptionDescriptor? Descriptor { get; set; }

	[JsonProperty("planId")]
	public string? PlanId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("addOns")]
	public List<RecurringBillingSubscriptionAddOn>? AddOns { get; set; }

	[JsonProperty("discounts")]
	public List<RecurringBillingSubscriptionDiscount>? Discounts { get; set; }

	[JsonProperty("transactionIds")]
	public List<string>? TransactionIds { get; set; }

	[JsonProperty("statusHistory")]
	public List<RecurringBillingSubscriptionStatusEvent>? StatusHistory { get; set; }
}
