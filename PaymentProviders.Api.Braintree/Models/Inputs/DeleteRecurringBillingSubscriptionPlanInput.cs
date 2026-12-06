using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteRecurringBillingSubscriptionPlanInput</c> input.</summary>
public class DeleteRecurringBillingSubscriptionPlanInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("id")]
	public string? Id { get; set; }
}
