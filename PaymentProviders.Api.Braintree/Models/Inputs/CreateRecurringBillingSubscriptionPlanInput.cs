using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateRecurringBillingSubscriptionPlanInput</c> input.</summary>
public class CreateRecurringBillingSubscriptionPlanInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("monetaryAmount")]
	public MonetaryAmountInput? MonetaryAmount { get; set; }

	[JsonProperty("billingFrequency")]
	public long? BillingFrequency { get; set; }

	[JsonProperty("billingDayOfMonth")]
	public long? BillingDayOfMonth { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("trial")]
	public RecurringBillingSubscriptionTrialInput? Trial { get; set; }

	[JsonProperty("modificationIds")]
	public List<string>? ModificationIds { get; set; }

	[JsonProperty("addOns")]
	public List<CreateRecurringBillingSubscriptionPlanAddOnInput>? AddOns { get; set; }

	[JsonProperty("discounts")]
	public List<CreateRecurringBillingSubscriptionPlanDiscountInput>? Discounts { get; set; }
}
