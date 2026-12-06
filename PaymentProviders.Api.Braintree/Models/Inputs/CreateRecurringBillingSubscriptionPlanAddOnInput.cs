using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateRecurringBillingSubscriptionPlanAddOnInput</c> input.</summary>
public class CreateRecurringBillingSubscriptionPlanAddOnInput
{
	[JsonProperty("addOnId")]
	public string? AddOnId { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }
}
