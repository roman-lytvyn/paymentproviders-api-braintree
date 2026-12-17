using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlanDiscount</c> type.</summary>
public class RecurringBillingSubscriptionPlanDiscount
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updatedAt")]
	public string? UpdatedAt { get; set; }
}
