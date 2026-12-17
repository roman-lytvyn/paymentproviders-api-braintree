using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateRecurringBillingSubscriptionPlanInput</c> input.</summary>
public class UpdateRecurringBillingSubscriptionPlanInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("monetaryAmount")]
	public MonetaryAmountInput? MonetaryAmount { get; set; }

	[JsonProperty("billingDayOfMonth")]
	public long? BillingDayOfMonth { get; set; }

	[JsonProperty("billingFrequency")]
	public long? BillingFrequency { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("trial")]
	public RecurringBillingSubscriptionTrialInput? Trial { get; set; }

	[JsonProperty("modificationIds")]
	public List<string>? ModificationIds { get; set; }

	[JsonProperty("addOns")]
	public List<UpdateRecurringBillingSubscriptionPlanAddOnInput>? AddOns { get; set; }

	[JsonProperty("discounts")]
	public List<UpdateRecurringBillingSubscriptionPlanDiscountInput>? Discounts { get; set; }
}
