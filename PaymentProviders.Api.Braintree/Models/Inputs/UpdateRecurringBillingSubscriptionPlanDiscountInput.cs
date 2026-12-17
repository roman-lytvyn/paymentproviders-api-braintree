using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateRecurringBillingSubscriptionPlanDiscountInput</c> input.</summary>
public class UpdateRecurringBillingSubscriptionPlanDiscountInput
{
	[JsonProperty("action")]
	public string? Action { get; set; }

	[JsonProperty("discountId")]
	public string? DiscountId { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }
}
