using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateRecurringBillingSubscriptionPlanDiscountTemplateInput</c> input.</summary>
public class UpdateRecurringBillingSubscriptionPlanDiscountTemplateInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }
}
