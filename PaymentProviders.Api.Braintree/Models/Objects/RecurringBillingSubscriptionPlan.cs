using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlan</c> type.</summary>
public class RecurringBillingSubscriptionPlan
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("price")]
	public MonetaryAmount? Price { get; set; }

	[JsonProperty("billingFrequency")]
	public long? BillingFrequency { get; set; }

	[JsonProperty("billingDayOfMonth")]
	public long? BillingDayOfMonth { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("trial")]
	public RecurringBillingSubscriptionTrial? Trial { get; set; }

	[JsonProperty("addOns")]
	public List<RecurringBillingSubscriptionPlanAddOn>? AddOns { get; set; }

	[JsonProperty("discounts")]
	public List<RecurringBillingSubscriptionPlanDiscount>? Discounts { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updatedAt")]
	public string? UpdatedAt { get; set; }
}
